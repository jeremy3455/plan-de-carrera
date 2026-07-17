using ExamSystem.Application.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthUseCase _authUseCase;

    public AuthController(IAuthUseCase authUseCase)
    {
        _authUseCase = authUseCase;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _authUseCase.LoginAsync(request.Email, request.Password);
            return Ok(result);
        }
        catch (Exception)
        {
            return BadRequest(new { message = "Error en el inicio de sesión" });
        }
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        try
        {
            var token = await _authUseCase.VerifyOtpAsync(request.Email, request.Code);
            return Ok(new { token });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp([FromBody] ResendOtpRequest request)
    {
        try
        {
            await _authUseCase.SendOtpAsync(request.Email);
            return Ok(new { message = "Código enviado" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record LoginRequest(string Email, string Password);
public record VerifyOtpRequest(string Email, string Code);
public record ResendOtpRequest(string Email);