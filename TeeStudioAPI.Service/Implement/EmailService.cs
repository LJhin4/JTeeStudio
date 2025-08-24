using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace TeeStudioAPI.Service.Implement;
public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var emailConfig = _config.GetSection("EmailOption");
        var smtpServer = emailConfig["SmtpServer"];
        var port = int.Parse(emailConfig["Port"] ?? "587");
        var enableSsl = bool.Parse(emailConfig["EnableSsl"] ?? "true");
        var username = emailConfig["Username"];
        var password = emailConfig["Password"];
        var senderEmail = emailConfig["SenderEmail"];
        var senderName = emailConfig["SenderName"];

        using var client = new SmtpClient(smtpServer, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = enableSsl
        };

        var mail = new MailMessage
        {
            From = new MailAddress(senderEmail, senderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mail.To.Add(toEmail);

        await client.SendMailAsync(mail);
    }
}