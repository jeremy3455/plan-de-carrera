using ExamSystem.Application.DTOs;
using ExamSystem.Application.Ports.In;
using ExamSystem.Application.Ports.Out;
using ExamSystem.Infrastructure.Persistence.Context;
using ExamSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExamSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExamController : ControllerBase
{
    private readonly IExamUseCase _examUseCase;
    private readonly IExamSessionRepository _sessionRepo;

    public ExamController(IExamUseCase examUseCase, IExamSessionRepository sessionRepo)
    {
        _examUseCase = examUseCase;
        _sessionRepo = sessionRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetExams()
    {
        var exams = await _examUseCase.GetActiveExamsAsync();
        return Ok(exams);
    }

    [HttpGet("{examId}")]
    public async Task<IActionResult> GetExam(int examId)
    {
        try
        {
            var exam = await _examUseCase.GetExamByIdAsync(examId);
            return Ok(exam);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{examId}/start")]
    public async Task<IActionResult> StartExam(int examId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers["User-Agent"].ToString();

        var session = new ExamSession
        {
            UserId = userId,
            ExamId = examId,
            IpAddress = ipAddress,
            UserAgent = userAgent
        };

        var createdSession = await _sessionRepo.CreateAsync(session);

        return Ok(new { sessionId = createdSession.SessionId });
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitExam([FromBody] SubmitExamDto dto)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            dto.UserId = userId;
            var result = await _examUseCase.SubmitExamAsync(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}