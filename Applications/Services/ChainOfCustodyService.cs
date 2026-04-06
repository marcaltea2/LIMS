using Applications.DTOs;
using Applications.Enums;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;
using System.Text;

namespace Applications.Services
{
    public class ChainOfCustodyService : IChainOfCustodyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly ISampleHistoryLoggerService _sampleHistoryLoggerService;

        public ChainOfCustodyService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IEmailService emailService, IActivityLoggerService activityLoggerService, ISampleHistoryLoggerService sampleHistoryLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _activityLoggerService = activityLoggerService;
            _sampleHistoryLoggerService = sampleHistoryLoggerService;
        }

        public async Task<ChainOfCustodyDto> Save(ChainOfCustodyDto dto)
        {
            dto.Client = null;

            foreach (var sample in dto.Samples)
            {
                sample.Product = null;
            }

            var chainOfCustody = _mapper.Map<ChainOfCustody>(dto);
            chainOfCustody.Client = null;
            chainOfCustody.CreatedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.CreatedDate = DateTime.UtcNow;

            // Generate QR codes for all samples
            foreach (var sample in chainOfCustody.Samples)
            {
                sample.QRCode = QRCodeHelper.GenerateQRCodeBase64(sample.SampleId.ToString());
            }

            _unitOfWork.ChainOfCustody.Add(chainOfCustody);
            await _unitOfWork.Save();

            // Log sample history for all samples in the chain of custody
            foreach (var sampleHistory in chainOfCustody.Samples)
            {
                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Submitted.ToString(), sampleHistory.Notes, sampleHistory.SampleId, null);
            }

            await _activityLoggerService.LogInfoAsync("COC/Save", "Chain Of Custody has been created.");

            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<ChainOfCustodyDto> Update(ChainOfCustodyDto dto)
        {
            dto.Client = null;

            foreach (var sample in dto.Samples)
            {
                sample.Product = null;
            }


            var chainOfCustody = _mapper.Map<ChainOfCustody>(dto);

            chainOfCustody.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.ModifiedDate = DateTime.UtcNow;
            chainOfCustody.Client = null;

            foreach (var sample in chainOfCustody.Samples)
            {
                if (sample.SampleId == Guid.Empty)
                    sample.SampleId = Guid.NewGuid();

                if (string.IsNullOrEmpty(sample.QRCode))
                    sample.QRCode = QRCodeHelper.GenerateQRCodeBase64(sample.SampleId.ToString());
            }

            chainOfCustody = await _unitOfWork.ChainOfCustody.UpdateCOC(chainOfCustody);
            await _unitOfWork.Save();

            // Log sample history for all samples in the chain of custody
            //foreach (var sampleHistory in chainOfCustody.Samples)
            //{
            //    await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Updated.ToString(), sampleHistory.Notes, sampleHistory.SampleId, null);
            //}

            await _activityLoggerService.LogInfoAsync("COC/Update", "Chain Of Custody has been updated.");

            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<bool> Delete(int id)
        {
            var chainOfCustody = await _unitOfWork.ChainOfCustody.Get(c => c.COCId == id);

            if (chainOfCustody == null)
            {
                return false;
            }

            chainOfCustody.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.ModifiedDate = DateTime.UtcNow;

            _unitOfWork.ChainOfCustody.SoftRemove(chainOfCustody);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("COC/Delete", "Chain Of Custody has been deleted.");
                        
            return true;
        }

        public async Task<ChainOfCustodyDto?> Get(int cocId)
        {
            var chainOfCustody = await _unitOfWork.ChainOfCustody.GetChainOfCustody(cocId);
            if (chainOfCustody == null)
            {
                return null;
            }
            chainOfCustody.Samples = chainOfCustody.Samples.OrderBy(s => s.SampledDate).ThenBy(s => s.Product.ProductName).ToList();
            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<IEnumerable<ChainOfCustodyDto>?> GetAll(int clientId)
        {
            var chainOfCustodies = await _unitOfWork.ChainOfCustody.GetChainOfCustodies(clientId);

            if (chainOfCustodies == null || !chainOfCustodies.Any())
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ChainOfCustodyDto>>(chainOfCustodies);
        }

        public async Task<ResultResponse> SendEmailCOCCreated(ChainOfCustodyDto coc)
        {
            var subject = $"Chain Of Custody Created - {coc?.COCNumber ?? ""} - {coc?.Client?.ClientName ?? ""}";

            var sb = new StringBuilder();
            sb.AppendLine("<p>Dear Laboratory Tester,</p>");
            sb.AppendLine($"<p><strong style='color:#007bff;'>Chain of Custody No: {coc?.COCNumber ?? ""}</strong></p>");
            sb.AppendLine($"<p>The following samples have been created for testing purposes upon request by <strong>{coc?.CreatedByUser.LastName ?? ""}, {coc?.CreatedByUser.FirstName ?? ""} {coc?.CreatedByUser.MiddleInitial ?? ""}</strong> from <strong>{coc?.Client?.ClientName ?? ""}</strong>:</p>");

            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse;'>");
            sb.AppendLine("<tr style='background-color:#f2f2f2;'>");
            sb.AppendLine("<th style='text-align:center;'>Sample Name</th>");
            sb.AppendLine("<th style='text-align:center;'>Sample Type</th>");
            sb.AppendLine("<th style='text-align:center;'>Sample Source</th>");
            sb.AppendLine("<th style='text-align:center;'>Date Sampled</th>");
            sb.AppendLine("<th style='text-align:center;'>Quantity</th>");
            sb.AppendLine("<th style='text-align:center;'>Test Required</th>");
            sb.AppendLine("<th style='text-align:center;'>Notes</th>");

            sb.AppendLine("</tr>");

            foreach (var sample in coc!.Samples)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{sample.Product.ProductName}</td>");
                sb.AppendLine($"<td>{sample.Product.ProductType?.ProductTypeName}</td>");
                sb.AppendLine($"<td>{sample.SampleSource}</td>");
                sb.AppendLine($"<td>{sample.SampledDate.ToString("dd-MMM-yy")}</td>");
                sb.AppendLine($"<td>{sample.Quantity}</td>");
                sb.AppendLine($"<td>{sample.TestPropertyCategory.TestPropertyCategoryName}</td>");
                sb.AppendLine($"<td>{sample.Notes}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");

            //var testers = await _unitOfWork.User.GetAll(u => u.IsActive && u.Role != null && u.Role.RoleName == RoleNames.Tester) ?? new List<User>();
            var testers = await _unitOfWork.User.GetUsersByRoleName(RoleNames.Tester) ?? new List<User>();

            var testerEmails = testers
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (testerEmails.Count == 0)
            {
                await _activityLoggerService.LogInfoAsync("COC Create/Email", "No active tester emails found. Email notification skipped.");
                return new ResultResponse(false, "No active tester emails found. Email not sent.");
            }

            try
            {
                var result = await _emailService.SendEmail(
                    toEmail: testerEmails,
                    ccEmail: new List<string>(),
                    bccEmail: new List<string>(),
                    subject: subject,
                    body: sb.ToString(),
                    urlPath: string.Empty,
                    attachments: null
                );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("COC Create/Email", "Notification email sent to testers successfully.");
                    return new ResultResponse(true, "Notification email sent successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("COC Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("COC Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"An error occurred while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailCOCUpdated(ChainOfCustodyDto coc)
        {
            var subject = $"Chain Of Custody Updated - {coc?.COCNumber ?? ""} - {coc?.Client?.ClientName ?? ""}";

            var sb = new StringBuilder();
            sb.AppendLine("<p>Dear Laboratory Tester,</p>");
            sb.AppendLine($"<p><strong style='color:#007bff;'>Chain of Custody No: {coc?.COCNumber ?? ""}</strong></p>");
            sb.AppendLine($"<p>Please be informed that the Chain of Custody has been <strong>updated</strong> by <strong>{coc?.ModifiedByUser?.LastName ?? ""}, {coc?.ModifiedByUser?.FirstName ?? ""} {coc?.ModifiedByUser?.MiddleInitial ?? ""}</strong> from <strong>{coc?.Client?.ClientName ?? ""}</strong>.</p>");
            sb.AppendLine("<p>The following samples are included for laboratory testing:</p>");

            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse;'>");
            sb.AppendLine("<tr style='background-color:#f2f2f2;'>");
            sb.AppendLine("<th style='text-align:center;'>Sample Name</th>");
            sb.AppendLine("<th style='text-align:center;'>Sample Type</th>");
            sb.AppendLine("<th style='text-align:center;'>Sample Source</th>");
            sb.AppendLine("<th style='text-align:center;'>Date Sampled</th>");
            sb.AppendLine("<th style='text-align:center;'>Quantity</th>");
            sb.AppendLine("<th style='text-align:center;'>Test Required</th>");
            sb.AppendLine("<th style='text-align:center;'>Notes</th>");

            sb.AppendLine("</tr>");

            foreach (var sample in coc!.Samples)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{sample.Product.ProductName}</td>");
                sb.AppendLine($"<td>{sample.Product.ProductType!.ProductTypeName}</td>");
                sb.AppendLine($"<td>{sample.SampleSource}</td>");
                sb.AppendLine($"<td>{sample.SampledDate.ToString("dd-MMM-yy")}</td>");
                sb.AppendLine($"<td>{sample.Quantity}</td>");
                sb.AppendLine($"<td>{sample.TestPropertyCategory.TestPropertyCategoryName}</td>");
                sb.AppendLine($"<td>{sample.Notes}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");

            //var testers = await _unitOfWork.User.GetAll(u => u.IsActive && u.Role != null && u.Role.RoleName == RoleNames.Tester) ?? new List<User>();
            var testers = await _unitOfWork.User.GetUsersByRoleName(RoleNames.Tester) ?? new List<User>();

            var testerEmails = testers
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (testerEmails.Count == 0)
            {
                await _activityLoggerService.LogInfoAsync("COC Create/Email", "No active tester emails found. Email notification skipped.");
                return new ResultResponse(false, "No active tester emails found. Email not sent.");
            }

            try
            {
                var result= await _emailService.SendEmail(
                    toEmail: testerEmails,
                    ccEmail: new List<string>(),
                    bccEmail: new List<string>(),
                    subject: subject,
                    body: sb.ToString(),
                    urlPath: string.Empty,
                    attachments: null
                );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("COC Update/Email", "Notification email sent to testers successfully.");
                    return new ResultResponse(true, "Notification email sent successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("COC Update/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("COC Update/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"An error occurred while sending email: {ex.Message}");
            }
        }

        public async Task<string> GenerateCOCNumber(string labLocationCode, string clientCode)
        {
            return await _unitOfWork.ChainOfCustody.GenerateCOCNumber(labLocationCode, clientCode);
        }
    }
}
