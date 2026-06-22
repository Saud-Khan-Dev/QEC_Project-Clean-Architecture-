using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

public class SendOTPNotificationByEmail(IConfiguration configuration) : INotificationService
{
  async Task INotificationService.SendOTPNotification(string email, string subject, string OTP)
  {
    var client = new SmtpClient(configuration["EmailSettings:GmailServer"], 587)
    {
      EnableSsl = true,
      Credentials = new NetworkCredential(configuration["EmailSettings:Email"], configuration["EmailSettings:Password"])
    };

    using var mail = new MailMessage
    {
      From = new MailAddress(configuration["EmailSettings:Email"]!),
      Subject = subject,
      Body = OTP,
      IsBodyHtml = false
    };
    mail.To.Add(email);
    await client.SendMailAsync(mail);
  }
}