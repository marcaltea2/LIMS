using Applications.Interfaces;
using Common.Helpers;
using Common.Helpers.Models;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace Applications.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClient;

        public EmailService(IOptions<EmailSettings> emailSettings, IHttpClientFactory httpClient, IConfiguration configuration)
        {
            _emailSettings = emailSettings.Value;
            _httpClient = httpClient;
            _configuration = configuration;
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

        public async Task SendEmail(List<string> toEmail, List<string> ccEmail, List<string> bccEmail, string subject, string body, string urlPath, List<IFormFile>? attachments, string token)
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

            await SendEmailWithTemplate(request, token);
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
    }
}
