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

        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            if (!EmailHelper.IsValidEmail(toEmail))
                return;

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            email.Body = new TextPart(isHtml ? "html" : "plain")
            {
                Text = body
            };

            using (var smtp = new SmtpClient())
            {
                await smtp.ConnectAsync(_emailSettings.SmtpServer,
                                        _emailSettings.Port,
                                        MailKit.Security.SecureSocketOptions.Auto);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
        }

        public async Task SendEmail(List<string> toEmail, 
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

                string azureToken;
                string accessToken;

                if (isAzureAdUser)
                {
                    try
                    {
                        // Try to get Azure AD token for user
                        //azureToken = await _azureADService.GetAzureAdToken();
                        azureToken = await GetAppOnlyToken();
                        accessToken = await _tokenService.GetToken(azureToken);
                    }
                    catch (MicrosoftIdentityWebChallengeUserException)
                    {
                        // User needs to consent - redirect or use app token
                        azureToken = await GetAppOnlyToken();
                        accessToken = await _tokenService.GetToken(azureToken);
                    }
                }
                else
                {
                    // Local user - use app-only token
                    azureToken = await GetAppOnlyToken();
                    accessToken = await _tokenService.GetToken(azureToken);
                }

                await SendEmailWithTemplate(request, accessToken);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
        }

        public async Task<int> SendEmailWithTemplate(EmailRequest request, string token)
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

            dataDictionary.Add("UrlPath", request.UrlPath);

            var data = new FormUrlEncodedContent(dataDictionary);

            var response = await httpClient.PostAsync(_configuration["API_URL:BAPI"] +
                                                                      "api/Email/sendemail", data);

            if ((int)response.StatusCode == 200)
                return 1;
            else
                return 0;
        }

        public async Task<bool> SendEmail(EmailRequest email)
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

                    //emailBodyBuilder.TextBody = email.Body;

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
                        //await smtp.AuthenticateAsync(_configuration["EmailConfig:UserName"], 
                        //                             _configuration["EmailConfig:Password"]);
                        await smtp.SendAsync(emailMessage);
                        await smtp.DisconnectAsync(true);
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public void AddRecipients(EmailRequest template, MimeMessage emailMessage)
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

        public bool IsValidEmail(string email)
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

        private async Task<string> GetAppOnlyToken()
        {
            var clientId = _configuration["AzureAd:ClientId"];
            var clientSecret = _configuration["AzureAd:ClientSecret"];
            var tenantId = _configuration["AzureAd:TenantId"];

            var app = Microsoft.Identity.Client.ConfidentialClientApplicationBuilder
                .Create(clientId)
                .WithClientSecret(clientSecret)
                .WithAuthority(new Uri($"https://login.microsoftonline.com/{tenantId}"))
                .Build();

            var scopes = new[] { "https://graph.microsoft.com/.default" };
            var result = await app.AcquireTokenForClient(scopes).ExecuteAsync();

            return result.AccessToken;

            //var clientId = _configuration["AzureAd:ClientId"];
            //var tenantId = _configuration["AzureAd:TenantId"];

            //var pca = PublicClientApplicationBuilder.Create(clientId)
            //    .WithAuthority(AzureCloudInstance.AzurePublic, tenantId)
            //    .Build();

            //var scopes = new[] { "api://99f3bd5c-a0d2-4017-a610-898ebf55dd90/.default" };

            //var result = await pca.AcquireTokenWithDeviceCode(scopes, callback =>
            //{
            //    //Console.WriteLine(callback.Message);
            //    return Task.CompletedTask;
            //}).ExecuteAsync();

            //return result.AccessToken;
        }
    }
}
