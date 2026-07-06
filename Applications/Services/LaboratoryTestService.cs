using Applications.DTOs;
using Applications.Enums;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class LaboratoryTestService : ILaboratoryTestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IEmailService _emailService;
        private readonly ISampleHistoryLoggerService _sampleHistoryLoggerService;

        public LaboratoryTestService(IUnitOfWork unitOfWork, 
                                     IMapper mapper, 
                                     IHttpContextAccessor httpContextAccessor, 
                                     IActivityLoggerService activityLoggerService,
                                     IEmailService emailService,
                                     ISampleHistoryLoggerService sampleHistoryLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _activityLoggerService = activityLoggerService;
            _emailService = emailService;
            _sampleHistoryLoggerService = sampleHistoryLoggerService;
        }
       

        public async Task<LaboratoryTestDto> Save(LaboratoryTestDto dto, string labLocationCode)
        {
            // Manually set TestProperty to null to avoid circular reference issues during mapping

            if (dto.TestResults != null)
            {
                foreach (var tr in dto.TestResults)
                {
                    tr.TestProperty = null;
                }
            }

            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.LTRNumber = await _unitOfWork.LaboratoryTest.GenerateLTRNumber(labLocationCode, laboratoryTest.Sample.Product.ProductType.ProductTypeCode);
            laboratoryTest.Sample = null!;
            //laboratoryTest.TestedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedDate = DateTime.UtcNow;
            laboratoryTest.StatusId = 2;

            await _unitOfWork.Sample.UpdateStatus(laboratoryTest.SampleId, 2); // Tested
            _unitOfWork.LaboratoryTest.Add(laboratoryTest);
            await _unitOfWork.Save();

            laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(laboratoryTest.LabTestId, false, false) ?? new LaboratoryTest();

            await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Tested.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId, laboratoryTest.TestedById);
            await _activityLoggerService.LogInfoAsync("LaboratoryTest/Save", "Laboratory Test has been created.");
           
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<LaboratoryTestDto> Update(LaboratoryTestDto dto)
        {

            // Manually set TestProperty to null to avoid circular reference issues during mapping

            if (dto.TestResults != null)
            {
                foreach (var tr in dto.TestResults)
                {
                    tr.TestProperty = null;
                }
            }

            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.ModifiedDate = DateTime.UtcNow;


            if (!dto.IsApproved) {
                laboratoryTest.Sample.StatusId = 2; // Ong-going Testing
                laboratoryTest.StatusId = 2; // Ong-going Testing
            }

            if (dto.IsReturned)
            {
                laboratoryTest.IsReturned = false;
                laboratoryTest.Sample.IsReturned = false;

                laboratoryTest.OICApprovedById = null;
                laboratoryTest.IsOICApproved = false;
            }

                    

            laboratoryTest = await _unitOfWork.LaboratoryTest.UpdateLabTest(laboratoryTest);
            await _unitOfWork.Save();

            if(dto.IsReturned)
                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Resubmitted.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
            else
                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Updated.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);

            await _activityLoggerService.LogInfoAsync("LaboratoryTest/Update", "Laboratory Test has been updated.");
                        
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<bool> ReturnLabTest(int id, string remarks)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var userRole = _httpContextAccessor.HttpContext?.User.GetUserRole();

            var result = await _unitOfWork.LaboratoryTest.ReturnLabTest(id, userId, userRole);

            if (result)
            {   
                var labTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false);

                await _unitOfWork.Save();
                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Returned.ToString(), remarks, labTest.SampleId, labTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/returnLabTest", "Laboratory Test has been returned.");
            }

            return result;
        }

        public async Task<bool> CertifyLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();
            var result = await _unitOfWork.LaboratoryTest.CertifyLabTest(id, userId);

            if (result)
            {
                if (laboratoryTest.ApprovedById == null)
                {
                    var approve = await _unitOfWork.LaboratoryTest.ApproveLabTest(id, userId);
                }

                await _unitOfWork.Save();

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Certified.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/CertifyLabTest", "Laboratory Test has been certified.");                
            }

            return result;
        }

        public async Task<bool> ApproveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();
            
            var result = await _unitOfWork.LaboratoryTest.ApproveLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Approved.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ApproveLabTest", "Laboratory Test has been approved.");
            }

            return result;
        }

        public async Task<bool> OICApproveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();

            var result = await _unitOfWork.LaboratoryTest.OICApproveLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.OICApproved.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/OICApproveLabTest", "Laboratory Test has been approved.");
            }

            return result;
        }

        public async Task<bool> AssignOICLabTest(int oicApproverId, int id, string? remarks)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();
            var result = await _unitOfWork.LaboratoryTest.AssignOICLabTest(oicApproverId, id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.AssignedOIC.ToString(), remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/Assign OIC Approver", "Laboratory Test has been assigned an OIC Approver.");
            }

            return result;
        }

        public async Task<bool> ArchiveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();
            var result = await _unitOfWork.LaboratoryTest.ArchiveLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _sampleHistoryLoggerService.LogSampleHistory(SampleHistoryActions.Archived.ToString(), laboratoryTest.Remarks, laboratoryTest.SampleId, laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ArchiveLabTest", "Laboratory Test has been archived.");
            }

            return result;
        }

        public async Task<bool> ArchiveLabTests(List<int> ids)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            var laboratoryTests = new List<LaboratoryTest>();
            foreach (var id in ids)
            {
                var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, false, false) ?? new LaboratoryTest();
                laboratoryTests.Add(laboratoryTest);
            }

            var result = await _unitOfWork.LaboratoryTest.ArchiveLabTests(ids, userId);
            if (result)
            {
                await _unitOfWork.Save();

                foreach (var laboratoryTest in laboratoryTests)
                {
                    await _sampleHistoryLoggerService.LogSampleHistory(
                        SampleHistoryActions.Archived.ToString(),
                        laboratoryTest.Remarks,
                        laboratoryTest.SampleId,
                        laboratoryTest.LabTestId);
                }

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ArchiveLabTests", "Group of Laboratory Test has been archived.");
            }
            return result;
        }
        public async Task<bool> UnarchiveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, true, false);

            if (laboratoryTest == null)
                return false; 

            var result = await _unitOfWork.LaboratoryTest.UnarchiveLabTest(id, userId);
            if (result)
            {
                await _unitOfWork.Save();
                await _sampleHistoryLoggerService.LogSampleHistory(
                    SampleHistoryActions.Unarchived.ToString(),
                    laboratoryTest.Remarks,
                    laboratoryTest.SampleId,
                    laboratoryTest.LabTestId);
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/unarchiveLabTest", "Laboratory Test has been unarchived.");
            }
            return result;
        }
        public async Task<bool> UnarchiveLabTests(List<int> ids)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            var laboratoryTests = new List<LaboratoryTest>();
            foreach (var id in ids)
            {
                var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, true, false) ?? new LaboratoryTest();
                laboratoryTests.Add(laboratoryTest);
            }

            var result = await _unitOfWork.LaboratoryTest.UnarchiveLabTests(ids, userId);
            if (result)
            {
                await _unitOfWork.Save();

                foreach (var laboratoryTest in laboratoryTests)
                {
                    await _sampleHistoryLoggerService.LogSampleHistory(
                        SampleHistoryActions.Unarchived.ToString(),
                        laboratoryTest.Remarks,
                        laboratoryTest.SampleId,
                        laboratoryTest.LabTestId);
                }

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/UnarchiveLabTests", "Group of Laboratory Test has been unarchived.");
            }
            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var laboratoryTest = await _unitOfWork.LaboratoryTest.Get(l => l.LabTestId == id);

            if (laboratoryTest == null)
            {
                return false;
            }

            laboratoryTest.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.ModifiedDate = DateTime.UtcNow;

            _unitOfWork.LaboratoryTest.SoftRemove(laboratoryTest);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("LaboratoryTest/DeleteLabTest", "Group of Laboratory Test has been deleted.");          

            return true;
        }

        public async Task<LaboratoryTestDto?> Get(int id, bool isArchived = false, bool includeUserImages = false)
        {
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(id, isArchived, includeUserImages);

            if (laboratoryTest == null)
            {
                return null;
            }

            laboratoryTest.TestResults = laboratoryTest.TestResults.OrderBy(r => r.RowNumber).ToList();
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<ApproversImagesDto> GetApproverImagesAsync(int id, bool isArchived = false)
        {
            var approversImages = await _unitOfWork.LaboratoryTest.GetApproversImagesAsync(id, isArchived);

            if (approversImages == null)
            {
                return null;
            }

            return _mapper.Map<ApproversImagesDto>(approversImages);
        }

        public async Task<DashboardCounts> GetDashboardCount(int? userId, int? clientId, string role)
        {
            return await _unitOfWork.LaboratoryTest.GetDashboardCount(userId, clientId, role);
        }

        public async Task<ResultResponse> SendEmailLabTestCreated(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Created - Subject for Certification and Approval ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""},</p>");
            sb.AppendLine($"<p>We are pleased to inform you that the <strong>Laboratory Test Report (LTR)</strong> for your submitted sample has been successfully created and is now subject for <strong>certification and approval</strong>.</p>");

            sb.AppendLine("<p>Below are the details of your submitted sample:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample.ChainOfCustody.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample.Product.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Our team will notify you once the certification and approval process has been completed.</p>");
            sb.AppendLine("<p>Thank you for your continued trust and partnership.</p>");

            var client = await _unitOfWork.User.Get(u => u.Id == labTest!.Sample.ChainOfCustody.CreatedBy) ?? new User();

            if (client == null || string.IsNullOrWhiteSpace(client.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active client email found. Email notification skipped."
                );
                return new ResultResponse(false, "No client email found. Email not sent.");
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
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", "Notification email sent to client successfully.");
                    return new ResultResponse(true, "Notification email sent successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestReturnedToTester(LaboratoryTestDto labTest)
        {
            var role = _httpContextAccessor.HttpContext?.User.GetUserRole();
            var subject = $"Laboratory Test Returned ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.TestedBy?.FullName ?? "Tester"}</p>");
            sb.AppendLine($"<p>This is to inform you that the following Laboratory Test Report (LTR)<strong>has been returned</strong> with remarks from the {role}.</p>");

            sb.AppendLine("<p>Below are the details of the returned laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Return Date:</strong> {labTest?.DateReturned?.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Sample?.LatestReturnHistory?.Remarks ?? ""}");

            sb.AppendLine("</p>");


            sb.AppendLine("<p>Please review the remarks and take the necessary action for clarification.</p>");
            sb.AppendLine("<p>Thank you for your attention and cooperation.</p>");


            var tester = await _unitOfWork.User.Get(u => u.Id == labTest!.TestedById) ?? new User();

            if (tester == null || string.IsNullOrWhiteSpace(tester.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active tester email found. Email notification skipped."
                );
                return new ResultResponse(false, "No tester email found. Notification email was not sent.");
            }

            var testerEmail = new List<string> { tester.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: testerEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", "Notification email sent to tester successfully.");
                    return new ResultResponse(true, "Notification email sent to tester successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestReturnedToCertifier(LaboratoryTestDto labTest)
        {
            var role = _httpContextAccessor.HttpContext?.User.GetUserRole();
            var subject = $"Laboratory Test Returned ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.CertifiedBy?.FullName ?? "Certifier"}</p>");
            sb.AppendLine($"<p>This is to inform you that the following Laboratory Test Report (LTR)<strong>has been returned</strong> with remarks from the {role}.</p>");

            sb.AppendLine("<p>Below are the details of the returned laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Return Date:</strong> {labTest?.DateReturned?.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Sample?.LatestReturnHistory?.Remarks ?? ""}");

            sb.AppendLine("</p>");


            sb.AppendLine("<p>Please review the remarks and take the necessary action for clarification.</p>");
            sb.AppendLine("<p>Thank you for your attention and cooperation.</p>");


            var certifier = await _unitOfWork.User.Get(u => u.Id == labTest!.CertifiedById) ?? new User();

            if (certifier == null || string.IsNullOrWhiteSpace(certifier.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active certifier email found. Email notification skipped."
                );
                return new ResultResponse(false, "No certifier email found. Notification email was not sent.");
            }

            var certifierEmail = new List<string> { certifier.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: certifierEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", "Notification email sent to certifier successfully.");
                    return new ResultResponse(true, "Notification email sent to certifier successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestResubmit(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Re-Submitted ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.CertifiedBy?.FullName ?? "Certifier"},</p>");
            sb.AppendLine($"<p>{labTest?.TestedBy?.FullName ?? "Tester"} <strong>has re-submitted</strong> the following Laboratory Test Report (LTR).</p>");

            sb.AppendLine("<p>Below are the details of the re-submitted laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Re-Submitted Date:</strong> {DateTime.Now:MMMM dd, yyyy}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");

            sb.AppendLine("</p>");


            sb.AppendLine("<p>Please proceed with the certification process as soon as possible.</p>");
            sb.AppendLine("<p>Thank you for your attention and cooperation.</p>");


            var certifier = await _unitOfWork.User.Get(u => u.Id == labTest!.CertifiedById) ?? new User();

            if (certifier == null || string.IsNullOrWhiteSpace(certifier.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active certifier email found. Email notification skipped."
                );
                return new ResultResponse(false, "No certifier email found. Notification email was not sent.");
            }

            var certifierEmail = new List<string> { certifier.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: certifierEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", "Notification email sent to certifier successfully.");
                    return new ResultResponse(true, "Notification email sent to certifier successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestToCertify(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Assigned for Certification ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.CertifiedBy?.FullName ?? "Certifier"},</p>");
            sb.AppendLine("<p>This is to inform you that you have been assigned to <strong>certify</strong> the following <strong>Laboratory Test Report (LTR)</strong>. The report is now ready for your review and certification.</p>");

            sb.AppendLine("<p>Below are the details of the laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please log in to the <strong>Laboratory Information Management System (LIMS)</strong> to review and complete the certification process at your earliest convenience.</p>");

            sb.AppendLine("<p>Thank you for your prompt attention.</p>");
            sb.AppendLine("<p><strong>Laboratory Information Management System (LIMS)</strong><br/>");
            sb.AppendLine($"Tested by: {labTest?.TestedBy?.FullName ?? ""}</p>");

            var certifier = await _unitOfWork.User.Get(u => u.Id == labTest!.CertifiedById) ?? new User();

            if (certifier == null || string.IsNullOrWhiteSpace(certifier.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active certifier email found. Email notification skipped."
                );
                return new ResultResponse(false, "No certifier email found. Notification email was not sent.");
            }

            var certifierEmail = new List<string> { certifier.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: certifierEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", "Notification email sent to certifier successfully.");
                    return new ResultResponse(true, "Notification email sent to certifier successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Create/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestToApprove(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Assigned for Approval ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.ApprovedBy?.FullName ?? "Approver"},</p>");
            sb.AppendLine("<p>This is to inform you that you have been assigned to <strong>approve</strong> the following <strong>Laboratory Test Report (LTR)</strong>. The report is now ready for your review and approval.</p>");

            sb.AppendLine("<p>Below are the details of the laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please log in to the <strong>Laboratory Information Management System (LIMS)</strong> to review and complete the approval process at your earliest convenience.</p>");

            sb.AppendLine("<p>Thank you for your prompt attention.</p>");
            sb.AppendLine("<p><strong>Laboratory Information Management System (LIMS)</strong><br/>");
            sb.AppendLine($"Tested by: {labTest?.TestedBy?.FullName ?? ""}</p>");

            var approver = await _unitOfWork.User.Get(u => u.Id == labTest!.ApprovedById) ?? new User();

            if (approver == null || string.IsNullOrWhiteSpace(approver.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active approver email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active approver email found. Email notification skipped.");
            }

            var approverEmail = new List<string> { approver.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: approverEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Approve/Email", "Notification email sent to approver successfully.");
                    return new ResultResponse(true, "Notification email sent to approver successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Approve/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Approve/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestToOICApprove(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Assigned for OIC Approval ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.OICApprovedBy?.FullName ?? "OIC"},</p>");
            sb.AppendLine("<p>This is to inform you that you have been assigned as the <strong>Officer-in-Charge (OIC) </strong> responsible for approving the following <strong>Laboratory Test Report (LTR)</strong>. The report is now ready for your review and approval.</p>");

            sb.AppendLine("<p>Below are the details of the laboratory test report:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample?.Product?.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample?.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample?.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Sample?.LatestOICHistory?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please log in to the <strong>Laboratory Information Management System (LIMS)</strong> to review and complete the approval process at your earliest convenience.</p>");

            sb.AppendLine("<p>Thank you for your prompt attention.</p>");
            sb.AppendLine("<p><strong>Laboratory Information Management System (LIMS)</strong><br/>");
            sb.AppendLine($"Tested by: {labTest?.TestedBy?.FullName ?? ""}</p>");

            var oicApprover = await _unitOfWork.User.Get(u => u.Id == labTest!.OICApprovedById) ?? new User();

            if (oicApprover == null || string.IsNullOrWhiteSpace(oicApprover.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Create/Email",
                    "No active oic approver email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active OIC approver email found. Email notification skipped.");
            }

            var oicApproverEmail = new List<string> { oicApprover.Email.Trim() };

            try
            {
                var result = await _emailService.SendEmail(
                                toEmail: oicApproverEmail,
                                ccEmail: new List<string>(),
                                bccEmail: new List<string>(),
                                subject: subject,
                                body: sb.ToString(),
                                urlPath: string.Empty,
                                attachments: null
                            );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test OIC Approve/Email", "Notification email sent to approver successfully.");
                    return new ResultResponse(true, "Notification email sent to OIC approver successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test OIC Approve/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test OIC Approve/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestCertified(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Certified - ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""},</p>");
            sb.AppendLine("<p>We are pleased to inform you that the <strong>Laboratory Test Report (LTR)</strong> has been <strong>successfully certified</strong>.</p>");

            sb.AppendLine("<p>Below are the details of the certified laboratory test:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample.ChainOfCustody.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample.Product.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>The Laboratory Test Report is now officially certified and available for your review and record.</p>");
            sb.AppendLine("<p>Thank you for your continued trust and partnership.</p>");

            var client = await _unitOfWork.User.Get(u => u.Id == labTest!.Sample.ChainOfCustody.CreatedBy) ?? new User();

            if (client == null || string.IsNullOrWhiteSpace(client.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Certified/Email",
                    "No active client email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active client email found. Email notification skipped.");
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
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Certified/Email", "Notification email sent to client successfully.");
                    return new ResultResponse(true, "Notification email sent to client successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Certified/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Certified/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }

        public async Task<ResultResponse> SendEmailLabTestApproved(LaboratoryTestDto labTest)
        {
            var subject = $"Laboratory Test Report Approved - ({labTest?.LTRNumber ?? ""})";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear {labTest?.Sample?.ChainOfCustody?.CreatedByUser?.FullName ?? ""},</p>");
            sb.AppendLine("<p>We are pleased to inform you that your <strong>Laboratory Test Report (LTR)</strong> has been <strong>officially approved</strong>.</p>");
            sb.AppendLine("<p>The report is now available and ready for printing.</p>");

            sb.AppendLine("<p>Below are the details of your approved laboratory test:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>LTR Number:</strong> {labTest?.LTRNumber ?? ""}<br/>");
            sb.AppendLine($"<strong>Client Name:</strong> {labTest?.Sample?.ChainOfCustody?.Client?.ClientName ?? ""}<br/>");
            sb.AppendLine($"<strong>Requested By:</strong> {labTest?.Sample.ChainOfCustody.CreatedByUser?.FullName ?? ""}<br/>");
            sb.AppendLine($"<strong>Product Name:</strong> {labTest?.Sample.Product.ProductName ?? ""}<br/>");
            sb.AppendLine($"<strong>Quantity:</strong> {labTest?.Sample.Quantity.ToString() ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Sampled:</strong> {labTest?.Sample.SampledDate.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Received:</strong> {labTest?.DateReceived.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Date Tested:</strong> {labTest?.DateTested.ToString("MMMM dd, yyyy") ?? ""}<br/>");
            sb.AppendLine($"<strong>Remarks:</strong> {labTest?.Remarks ?? ""}");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>You may now print the approved Laboratory Test Report from the system.</p>");
            sb.AppendLine("<p>Thank you for your continued trust and partnership.</p>");

            var client = await _unitOfWork.User.Get(u => u.Id == labTest!.Sample.ChainOfCustody.CreatedBy) ?? new User();

            if (client == null || string.IsNullOrWhiteSpace(client.Email))
            {
                await _activityLoggerService.LogInfoAsync(
                    "Laboratory Test Approved/Email",
                    "No active client email found. Email notification skipped."
                );
                return new ResultResponse(false, "No active client email found. Email notification skipped.");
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
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Approved/Email", "Notification email sent to client successfully.");
                    return new ResultResponse(true, "Notification email sent to client successfully.");
                }
                else
                {
                    await _activityLoggerService.LogInfoAsync("Laboratory Test Approved/Email", $"Failed to send notification email: {result.Message}");
                    return new ResultResponse(false, $"Failed to send email: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                await _activityLoggerService.LogInfoAsync("Laboratory Test Approved/Email", $"Exception: {ex.Message}");
                return new ResultResponse(false, $"Error while sending email: {ex.Message}");
            }
        }
    }
}
