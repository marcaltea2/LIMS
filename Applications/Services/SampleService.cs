using Applications.DTOs;
using Applications.Enums;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class SampleService : ISampleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;
        private readonly ISampleHistoryLoggerService _sampleHistoryLoggerService;

        public SampleService(IUnitOfWork unitOfWork, 
                             IMapper mapper, 
                             IActivityLoggerService activityLoggerService, 
                             IHttpContextAccessor httpContextAccessor,
                             IEmailService emailService,
                             ISampleHistoryLoggerService sampleHistoryLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _activityLoggerService = activityLoggerService;
            _sampleHistoryLoggerService = sampleHistoryLoggerService;
        }

        public async Task<SampleDto?> UpdateStatus(SampleDto sampleDto)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var sample = _mapper.Map<Sample>(sampleDto);

            sample.StatusId = sample.IsReturned ? 6 : 1; // 6 - Sample Returned, 1 - In-transit
            sample.ReceivedById = sample.IsReceived ? userId : null;
            sample.ReturnedById = sample.IsReturned ? userId : null;

            var updatedSample = await _unitOfWork.Sample.UpdateStatus(sample);

            await _unitOfWork.Save();

            var action = updatedSample.IsReturned
                ? SampleHistoryActions.Returned.ToString()
                : SampleHistoryActions.Received.ToString();

            await _sampleHistoryLoggerService.LogSampleHistory(action, updatedSample.Remarks, updatedSample.SampleId, null);
            await _activityLoggerService.LogInfoAsync("Sample/UpdateStatus", "Request Sample for testing (Received/Returned) has been updated.");

            return _mapper.Map<SampleDto>(updatedSample);
        }

        public async Task<SampleDto?> Get(Guid sampleId)
        {
            var sample = await _unitOfWork.Sample.Get(s => s.SampleId == sampleId, includeProperties: "Product,ChainOfCustody");

            if (sample == null)
            {
                return null;
            }

            return _mapper.Map<SampleDto>(sample);
        }

        public async Task<SampleDto?> GetSample(Guid sampleId)
        {
            var sample = await _unitOfWork.Sample.GetSample(sampleId);

            if (sample == null)
            {
                return null;
            }

            return _mapper.Map<SampleDto>(sample);
        }

        public async Task<IEnumerable<SamplesList>> GetSamples(string category, string role, int? clientId, int userId)
        {
            return await _unitOfWork.Sample.GetSamples(category, role, clientId, userId);
        }

        public async Task<SampleDto?> ResubmitSample(SampleDto sample)
        {
            var forUpdateSample = _mapper.Map<Sample>(sample);
            var result = await _unitOfWork.Sample.ResubmitSample(forUpdateSample);
            await _unitOfWork.Save();

            if (result)
            {
                var updatedSample = await _unitOfWork.Sample.GetSample(sample.SampleId);

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Resubmitted.ToString(), updatedSample.Notes, updatedSample.SampleId, null);
                return _mapper.Map<SampleDto>(updatedSample);
            }

            return null;
        }

        public async Task<ResultResponse> SendEmailSampleReturn(SampleDto sample)
        {
            var subject = $"Sample Returned with Remarks";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {sample.ChainOfCustody.CreatedByUser?.FullName ?? ""},</p>");
            sb.AppendLine($"<p>Please be informed that a <strong>sample has been returned</strong> with remarks from the tester.</p>");

            sb.AppendLine("<p>Below are the details of the returned sample:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>Sample Name:</strong> {sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Sample Type:</strong> {sample?.Product?.ProductType?.ProductTypeName ?? ""}<br/>");
            sb.AppendLine($"<strong>Sample Source:</strong> {sample?.SampleSource ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Test Required:</strong> {sample?.TestPropertyCategory?.TestPropertyCategoryName ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {sample?.Remarks ?? ""}<br/>");
            sb.AppendLine($"<strong>Return Date:</strong> {sample?.DateReturned?.ToString("MMMM dd, yyyy") ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please review the remarks and take the necessary action for clarification.</p>");
            sb.AppendLine("<p>Thank you for your attention and cooperation.</p>");

            var client = await _unitOfWork.User.Get(u => u.Id == sample!.ChainOfCustody.CreatedBy) ?? new User();

            if (client == null || string.IsNullOrWhiteSpace(client.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Sample Return/Email",
                    "No active client email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active client email found. Notification skipped.");
            }

            var clientEmail = new List<string> { client.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: clientEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Sample Return/Email", "Notification email sent to client.");
                    return new ResultResponse(true, "Notification email sent to client successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Sample Return/Email", $"Failed to send email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Sample Return/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailSampleReceived(SampleDto sample)
        {
            var subject = $"Sample Received for Laboratory Testing";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {sample.ChainOfCustody.CreatedByUser?.FullName ?? ""},</p>");
            sb.AppendLine($"<p>We are pleased to inform you that your submitted sample has been <strong>officially received</strong> for laboratory testing by our team.</p>");
            sb.AppendLine("<p>Below are the details of your submitted sample:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>Sample Name:</strong> {sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Sample Type:</strong> {sample?.Product?.ProductType?.ProductTypeName ?? ""}<br/>");
            sb.AppendLine($"<strong>Sample Source:</strong> {sample?.SampleSource ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Test Required:</strong> {sample?.TestPropertyCategory?.TestPropertyCategoryName ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {sample?.Remarks ?? ""}<br/>");
            sb.AppendLine($"<strong>Received Date:</strong> {sample?.DateReceived?.ToString("MMMM dd, yyyy") ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Our laboratory team will now proceed with the testing process. You will be notified once the <strong>Laboratory Test Report (LTR)</strong> has been created and is ready for certification and approval.</p>");
            sb.AppendLine("<p>Thank you for your continued trust and partnership with us.</p>");

            var client = await _unitOfWork.User.Get(u => u.Id == sample!.ChainOfCustody.CreatedBy) ?? new User();

            if (client == null || string.IsNullOrWhiteSpace(client.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Sample Received/Email",
                    "No active client email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active client email found. Notification skipped.");
            }

            var clientEmail = new List<string> { client.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: clientEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Sample Received/Email", "Notification email sent to client.");
                    return new ResultResponse(true, "Notification email sent to client successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Sample Received/Email", $"Failed to send email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Sample Received/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailSampleResubmitted(SampleDto sample)
        {
            var clientName = sample?.ChainOfCustody?.CreatedByUser?.FullName ?? "Client";
            var productName = sample?.Product?.ProductName ?? "Unknown Product";

            var subject = $"Sample Re-Submitted by {clientName} - {productName}";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear Tester,</p>");
            sb.AppendLine($"<p><strong>{clientName}</strong> has <strong>re-submitted a previously returned sample</strong> for testing.</p>");

            sb.AppendLine("<p>Below are the details of the re-submitted sample:</p>");
            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>Sample Name:</strong> {productName}<br/>");
            sb.AppendLine($"<strong>Sample Type:</strong> {sample?.Product?.ProductType?.ProductTypeName ?? ""}<br/>");
            sb.AppendLine($"<strong>Sample Source:</strong> {sample?.SampleSource ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Test Required:</strong> {sample?.TestPropertyCategory?.TestPropertyCategoryName ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {sample?.Remarks ?? ""}<br/>");
            sb.AppendLine($"<strong>Re-Submitted Date:</strong> {DateTime.Now:MMMM dd, yyyy}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please proceed with the testing process as soon as possible.</p>");
            sb.AppendLine("<p>Thank you for your cooperation.</p>");

            var testers = await _unitOfWork.User.GetUsersByRoleName(RoleNames.Tester) ?? new List<User>();

            var testerEmails = testers
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (testerEmails.Count == 0)
            {
                await _activityLoggerService.LogInfoAsync("Sample Resubmit/Email", "No active tester emails found. Email notification skipped.");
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
                    await _activityLoggerService.LogInfoAsync("Sample Resubmit/Email", "Notification email sent to testers successfully.");
                    return new ResultResponse(true, "Notification email sent successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Sample Resubmit/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Sample Resubmission/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }
    }
}
