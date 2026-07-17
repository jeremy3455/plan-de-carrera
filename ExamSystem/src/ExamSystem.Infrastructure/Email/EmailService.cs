using ExamSystem.Application.Ports.Out;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ExamSystem.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOtpEmailAsync(string toEmail, string otpCode, string userName)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _config["Email:SenderName"],
            _config["Email:SenderEmail"]));

        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = "Tu código de verificación — ExamSystem";

        message.Body = new TextPart("html")
        {
            Text = $@"
            <div style='font-family: Arial; max-width: 400px; margin: auto;'>
                <h2 style='color: #4F46E5;'>ExamSystem</h2>
                <p>Hola <strong>{userName}</strong>,</p>
                <p>Tu código de verificación es:</p>
                <div style='font-size: 36px; font-weight: bold; 
                            letter-spacing: 8px; color: #4F46E5;
                            text-align: center; padding: 20px;
                            background: #F3F4F6; border-radius: 8px;'>
                    {otpCode}
                </div>
                <p style='color: #6B7280;'>Expira en <strong>5 minutos</strong>.</p>
            </div>"
        };

        using var client = new SmtpClient();

        // Usar SSL en puerto 465
        await client.ConnectAsync("smtp.gmail.com", 465, true);

        await client.AuthenticateAsync(
            _config["Email:User"],
            _config["Email:Password"]);

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}