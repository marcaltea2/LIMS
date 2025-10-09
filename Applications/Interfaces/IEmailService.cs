using Common.Helpers.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
        Task SendEmail(List<string> toEmail, List<string> ccEmail, List<string> bccEmail, string subject, string body, string urlPath, List<IFormFile>? attachments);
        Task<int> SendEmailWithTemplate(EmailRequest request, string token);
        Task<bool> SendEmail(EmailRequest email);
    }
}
