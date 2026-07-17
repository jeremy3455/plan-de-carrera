using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.Ports.Out
{
    public interface IEmailService
    {
        Task SendOtpEmailAsync(string toEmail, string otpCode, string userName);
    }
}
