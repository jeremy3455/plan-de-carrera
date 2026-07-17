using ExamSystem.Application.DTOs;
using ExamSystem.Application.Ports.In;
using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.UseCases.Auth;

public class LoginUseCase : IAuthUseCase
{
    private readonly IUserRepository _userRepo;
    private readonly IOtpRepository _otpRepo;
    private readonly IEmailService _emailService;
    private readonly IJwtService _jwtService;
    private readonly IPasswordService _passwordService;

    public LoginUseCase(
        IUserRepository userRepo,
        IOtpRepository otpRepo,
        IEmailService emailService,
        IJwtService jwtService,
        IPasswordService passwordService)
    {
        _userRepo = userRepo;
        _otpRepo = otpRepo;
        _emailService = emailService;
        _jwtService = jwtService;
        _passwordService = passwordService;
    }

    public async Task<LoginResultDto> LoginAsync(string email, string password)
    {
        var user = await _userRepo.GetByEmailAsync(email)
            ?? throw new Exception("Usuario no encontrado");

        if (!_passwordService.VerifyPassword(password, user.PasswordHash))
            throw new Exception("Contraseña incorrecta");

        await SendOtpAsync(email);

        return new LoginResultDto
        {
            RequiresOtp = true,
            UserName = user.FullName,
            Email = user.Email
        };
    }

    public async Task SendOtpAsync(string email)
    {
        var user = await _userRepo.GetByEmailAsync(email)
            ?? throw new Exception("Usuario no encontrado");

        var code = "123456"; // código fijo para desarrollo

        var otp = new OtpCode
        {
            UserId = user.UserId,
            Code = code,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            IsUsed = false
        };

        await _otpRepo.CreateAsync(otp);

        // Email comentado — red corporativa bloquea SMTP
        // await _emailService.SendOtpEmailAsync(user.Email, code, user.FullName);
    }
    public async Task<string> VerifyOtpAsync(string email, string code)
    {
        var user = await _userRepo.GetByEmailAsync(email)
            ?? throw new Exception("Usuario no encontrado");

        var otp = await _otpRepo.GetValidOtpAsync(user.UserId, code)
            ?? throw new Exception("Código inválido o expirado");

        await _otpRepo.MarkAsUsedAsync(otp.OtpId);

        var roles = user.UserRoles.Select(ur => ur.Role.DataName).ToList();
        return _jwtService.GenerateToken(user, roles);
    }
}