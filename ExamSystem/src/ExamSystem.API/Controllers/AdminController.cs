using ExamSystem.Application.DTOs;
using ExamSystem.Application.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExamSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminUseCase _adminUseCase;

    public AdminController(IAdminUseCase adminUseCase)
    {
        _adminUseCase = adminUseCase;
    }

    [HttpPost("exams")]
    public async Task<IActionResult> CreateExam([FromBody] CreateExamDto dto)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var exam = await _adminUseCase.CreateExamAsync(dto, userId);
            return Ok(exam);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("questions")]
    public async Task<IActionResult> AddQuestion([FromBody] CreateQuestionDto dto)
    {
        try
        {
            var question = await _adminUseCase.AddQuestionAsync(dto);
            return Ok(question);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("monitoring/{examId}")]
    public async Task<IActionResult> GetMonitoring(int examId)
    {
        try
        {
            var summary = await _adminUseCase.GetMonitoringAsync(examId);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("questions/{questionId}")]
    public async Task<IActionResult> DeleteQuestion(int questionId)
    {
        try
        {
            await _adminUseCase.DeleteQuestionAsync(questionId);
            return Ok(new { message = "Pregunta eliminada" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}