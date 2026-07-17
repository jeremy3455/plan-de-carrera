using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.Ports.Out
{
    public interface IOtpRepository
    {
        Task<OtpCode> CreateAsync(OtpCode otp);
        Task<OtpCode?> GetValidOtpAsync(int userId, string code);
        Task MarkAsUsedAsync(int otpId);
    }
}
