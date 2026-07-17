using ExamSystem.Application.DTOs;
using ExamSystem.Application.Ports.In;
using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.UseCases.Admin;

public class AdminUseCase : IAdminUseCase
{
    private readonly IExamRepository _examRepo;
    private readonly IExamSessionRepository _sessionRepo;

    public AdminUseCase(IExamRepository examRepo, IExamSessionRepository sessionRepo)
    {
        _examRepo = examRepo;
        _sessionRepo = sessionRepo;
    }

    public async Task<ExamDto> CreateExamAsync(CreateExamDto dto, int userId)
    {
        var exam = new Exam
        {
            TopicId = dto.TopicId,
            Title = dto.Title,
            Description = dto.Description,
            TimeLimitMin = dto.TimeLimitMin,
            PassingScore = dto.PassingScore,
            CreatedByUser = userId
        };

        var created = await _examRepo.CreateAsync(exam);

        return new ExamDto
        {
            ExamId = created.ExamId,
            Title = created.Title,
            Description = created.Description,
            TimeLimitMin = created.TimeLimitMin
        };
    }

    public async Task<QuestionDto> AddQuestionAsync(CreateQuestionDto dto)
    {
        var exam = await _examRepo.GetByIdWithQuestionsAsync(dto.ExamId)
            ?? throw new Exception("Examen no encontrado");

        var question = new Question
        {
            ExamId = dto.ExamId,
            QuestionText = dto.QuestionText,
            QuestionType = dto.QuestionType,
            Points = dto.Points,
            OrderIndex = exam.Questions.Count + 1,
            AnswerOptions = dto.Options.Select((o, i) => new AnswerOption
            {
                OptionText = o.OptionText,
                IsCorrect = o.IsCorrect,
                OrderIndex = i + 1
            }).ToList()
        };

        exam.Questions.Add(question);
        await _examRepo.UpdateAsync(exam);

        return new QuestionDto
        {
            QuestionId = question.QuestionId,
            QuestionText = question.QuestionText,
            QuestionType = question.QuestionType.ToString(),
            Points = question.Points,
            OrderIndex = question.OrderIndex
        };
    }

    public async Task<List<ExamSessionSummaryDto>> GetMonitoringAsync(int examId)
    {
        var sessions = await _sessionRepo.GetByExamIdAsync(examId);

        return sessions.Select(s => new ExamSessionSummaryDto
        {
            SessionId = s.SessionId,
            UserName = s.User.FullName,
            Status = s.Status,
            Percentage = s.Result?.Percentage,
            IsPassed = s.Result?.IsPassed,
            SuspiciousEvents = s.ProctorEvents.Count,
            StartedAt = s.StartedAt
        }).ToList();
    }

    public async Task DeleteQuestionAsync(int questionId)
    {
        await _examRepo.DeleteQuestionAsync(questionId);
    }
}
