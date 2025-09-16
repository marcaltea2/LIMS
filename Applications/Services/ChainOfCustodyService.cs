using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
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
        private readonly IAuditLogService _auditLogService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;

        public ChainOfCustodyService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService, IHttpContextAccessor httpContextAccessor, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
        }

        public async Task<ChainOfCustodyDto> Save(ChainOfCustodyDto dto)
        {
            dto.Client = null;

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

            //await SendEmailToTesters(chainOfCustody.COCId);

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Save",
                Remarks = $"Chain Of Custody has been created."
            });

            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<ChainOfCustodyDto> Update(ChainOfCustodyDto dto)
        {
            dto.Client = null;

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
            
            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Update",
                Remarks = $"Chain Of Custody has been updated."
            });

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

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Delete",
                Remarks = $"Chain of Custody has been deleted."
            });

            return true;
        }

        public async Task<ChainOfCustodyDto?> Get(Expression<Func<ChainOfCustody, bool>> filter)
        {
            var chainOfCustody = await _unitOfWork.ChainOfCustody.GetChainOfCustody(filter);

            if (chainOfCustody==null)
            {
                return null;
            }

            chainOfCustody.Samples = chainOfCustody.Samples.OrderBy(s => s.SampledDate).ThenBy(s => s.Product.ProductName).ToList();
            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<IEnumerable<ChainOfCustodyDto>?> GetAll(Expression<Func<ChainOfCustody, bool>>? filter = null)
        {
            var chainOfCustodies = await _unitOfWork.ChainOfCustody.GetChainOfCustodies(filter);

            if (chainOfCustodies == null || !chainOfCustodies.Any())
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ChainOfCustodyDto>>(chainOfCustodies);
        }

        private async Task SendEmailToTesters(int id)
        {
            var coc = await _unitOfWork.ChainOfCustody.GetChainOfCustody(c => c.COCId == id);

            var subject = $"Chain Of Custody Created - {coc?.Client?.ClientName ?? ""}";

            var sb = new StringBuilder();
            sb.AppendLine("<p>Dear Laboratory Tester,</p>");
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

            foreach (var sample in coc.Samples)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{sample.Product.ProductName}</td>");
                sb.AppendLine($"<td>{sample.Product.ProductType.ProductTypeName}</td>");
                sb.AppendLine($"<td>{sample.SampleSource}</td>");
                sb.AppendLine($"<td>{sample.SampledDate.ToString("dd-MMM-yy")}</td>");
                sb.AppendLine($"<td>{sample.Quantity}</td>");
                sb.AppendLine($"<td>{sample.TestRequired}</td>");
                sb.AppendLine($"<td>{sample.Notes}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");

            var testers = await _unitOfWork.User.GetAll(u => u.Role.RoleName == "Tester" && u.IsActive);
            foreach (var tester in testers)
            {
                await _emailService.SendEmailAsync(tester.Email, subject, sb.ToString(), true);
            }
        }
    }
}
