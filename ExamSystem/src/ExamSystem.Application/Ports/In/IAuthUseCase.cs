using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Application.DTOs;

namespace ExamSystem.Application.Ports.In;

public interface IAuthUseCase
{
    Task<LoginResultDto> LoginAsync(string email, string password);
    Task SendOtpAsync(string email);
    Task<string> VerifyOtpAsync(string email, string code);
}
