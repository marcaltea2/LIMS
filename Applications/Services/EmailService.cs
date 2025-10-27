using Applications.Interfaces;
using Common.Helpers;
using Common.Helpers.Models;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using MimeKit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClient;
        private readonly IAzureADService _azureADService;
        private readonly ITokenService _tokenService;

        public EmailService(IOptions<EmailSettings> emailSettings, 
                            IHttpClientFactory httpClient, 
                            IConfiguration configuration,
                            IAzureADService azureADService,
                            ITokenService tokenService)
        {
            _emailSettings = emailSettings.Value;
            _httpClient = httpClient;
            _configuration = configuration;
            _azureADService = azureADService;
            _tokenService = tokenService;
        }

        //public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        //{
        //    if (!EmailHelper.IsValidEmail(toEmail))
        //        return;

        //    var email = new MimeMessage();
        //    email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
        //    email.To.Add(MailboxAddress.Parse(toEmail));
        //    email.Subject = subject;

        //    email.Body = new TextPart(isHtml ? "html" : "plain")
        //    {
        //        Text = body
        //    };

        //    using (var smtp = new SmtpClient())
        //    {
        //        await smtp.ConnectAsync(_emailSettings.SmtpServer,
        //                                _emailSettings.Port,
        //                                MailKit.Security.SecureSocketOptions.Auto);
        //        await smtp.SendAsync(email);
        //        await smtp.DisconnectAsync(true);
        //    }
        //}

        public async Task<ResultResponse> SendEmail(List<string> toEmail, 
                                    List<string> ccEmail, 
                                    List<string> bccEmail, 
                                    string subject, 
                                    string body, 
                                    string urlPath, 
                                    List<IFormFile>? attachments)
        {
            EmailRequest request = new EmailRequest()
            {
                Subject = subject,
                Body = body,
                To = toEmail,
                Cc = ccEmail,
                Bcc = bccEmail,
                UrlPath = urlPath,
                Attachments = attachments
            };

            try
            {
                // Check if user is Azure AD user
                var isAzureAdUser = await _azureADService.IsAzureAdUser();

                string? azureToken;
                string accessToken;

                if (isAzureAdUser)
                {
                    azureToken = await _azureADService.GetAzureAdToken();

                    if (string.IsNullOrWhiteSpace(azureToken))
                        return new ResultResponse(false, "Failed to acquire Azure AD token.");

                    accessToken = await _tokenService.GetToken(azureToken!);

                    var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(accessToken);

                    if (tokenResponse?.token == null)
                        return new ResultResponse(false, "Failed to retrieve API token for Azure AD user.");

                    var result = await SendEmailWithTemplate(request, tokenResponse!.token!);

                    return result;
                }
                else
                {
                    var result = await SendEmailLocal(request);
                    return result;
                }
            }
            catch (Exception ex)
            {
                return new ResultResponse(false, $"Failed to send email: {ex.Message}");
            }
        }

        private async Task<ResultResponse> SendEmailWithTemplate(EmailRequest request, string token)
        {
            try
            {
                var httpClient = _httpClient.CreateClient();

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var dataDictionary = new Dictionary<string, string>();
                dataDictionary.Add("Subject", request.Subject);
                dataDictionary.Add("Body", request.Body);

                int emailToIndex = 0;
                if (request.To is not null)
                    foreach (var email in request.To)
                    {
                        dataDictionary.Add($"To[{emailToIndex}]", email);
                        emailToIndex++;
                    }

                int emailCcIndex = 0;
                if (request.Cc is not null)
                    foreach (var email in request.Cc)
                    {
                        dataDictionary.Add($"Cc[{emailCcIndex}]", email);
                        emailCcIndex++;
                    }

                int emailBccIndex = 0;
                if (request.Bcc is not null)
                    foreach (var email in request.Bcc)
                    {
                        dataDictionary.Add($"Bcc[{emailBccIndex}]", email);
                        emailBccIndex++;
                    }

                //dataDictionary.Add("UrlPath", request.UrlPath);
                dataDictionary.Add("UrlPath", "https://www.petron.com/");

                var data = new FormUrlEncodedContent(dataDictionary);

                var response = await httpClient.PostAsync(_configuration["API_URL:BAPI"] +
                                                                          "api/Email/sendemailwithtemplateLIMS", data);

                if ((int)response.StatusCode == 200)
                    return new ResultResponse(true, "Email successfully sent.");
                else
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    return new ResultResponse(false, $"Failed to send email. Status: {(int)response.StatusCode} ({response.StatusCode}), Details: {responseBody}");
                }
            }
            catch (HttpRequestException ex)
            {
                return new ResultResponse(false, $"Network error while sending email: {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ResultResponse(false, $"Unexpected error: {ex.Message}");
            }
        }

        private async Task<ResultResponse> SendEmailLocal(EmailRequest email)
        {
            try
            {
                using (var emailMessage = new MimeMessage())
                {
                    #region Sender and Recipients
                    emailMessage.From.Add(new MailboxAddress("Petron - LIMS",
                                                             _configuration["EmailSettings:SenderEmail"]
                                         ));

                    AddRecipients(email, emailMessage);
                    #endregion

                    #region Subject and Body
                    emailMessage.Subject = email.Subject;

                    var emailBodyBuilder = new BodyBuilder
                    {
                        HtmlBody = email.Body
                    };

                    if (email.Attachments != null)
                    {
                        foreach (var attachment in email.Attachments!)
                        {
                            emailBodyBuilder.Attachments.Add(attachment.FileName, attachment.OpenReadStream());
                        }
                    }

                    emailMessage.Body = emailBodyBuilder.ToMessageBody();
                    #endregion

                    using (var smtp = new SmtpClient())
                    {
                        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpServer"],
                                                Convert.ToInt32(_configuration["EmailSettings:Port"]),
                                                MailKit.Security.SecureSocketOptions.Auto);
                        await smtp.SendAsync(emailMessage);
                        await smtp.DisconnectAsync(true);
                    }
                }

                return new ResultResponse(true, "Email successfully sent.");
            }
            catch (SmtpCommandException ex)
            {
                return new ResultResponse(false, $"SMTP command error: {ex.Message} (StatusCode: {ex.StatusCode})");
            }
            catch (SmtpProtocolException ex)
            {
                return new ResultResponse(false, $"SMTP protocol error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ResultResponse(false, $"Unexpected error while sending email: {ex.Message}");
            }
        }

        private void AddRecipients(EmailRequest template, MimeMessage emailMessage)
        {
            foreach (var emailTo in template.To)
            {
                var trimmedEmail = emailTo?.Trim();

                if (string.IsNullOrEmpty(trimmedEmail))
                    continue;

                if (!IsValidEmail(trimmedEmail))
                    throw new Exception($"{trimmedEmail} is not a valid email (to)");

                emailMessage.To.Add(new MailboxAddress("Email Receiver", trimmedEmail));
            }

            foreach (var emailTo in template.To)
            {
                var trimmed = emailTo?.Trim();

                if (string.IsNullOrEmpty(trimmed))
                    continue;

                if (!IsValidEmail(trimmed))
                    throw new Exception($"{trimmed} is not a valid email (to)");

                emailMessage.To.Add(new MailboxAddress("Email Receiver", trimmed));
            }

            foreach (var ccTo in template.Cc)
            {
                var trimmed = ccTo?.Trim();

                if (string.IsNullOrEmpty(trimmed))
                    continue;

                if (!IsValidEmail(trimmed))
                    throw new Exception($"{trimmed} is not a valid email (cc)");

                emailMessage.Cc.Add(new MailboxAddress("Cc Receiver", trimmed));
            }

            foreach (var bccTo in template.Bcc)
            {
                var trimmed = bccTo?.Trim();

                if (string.IsNullOrEmpty(trimmed))
                    continue;

                if (!IsValidEmail(trimmed))
                    throw new Exception($"{trimmed} is not a valid email (bcc)");

                emailMessage.Bcc.Add(new MailboxAddress("Bcc Receiver", trimmed));
            }

        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
