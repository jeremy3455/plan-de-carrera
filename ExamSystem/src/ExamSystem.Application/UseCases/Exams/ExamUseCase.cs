using ExamSystem.Application.DTOs;
using ExamSystem.Application.Ports.In;
using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.UseCases.Exams;

public class ExamUseCase : IExamUseCase
{
    private readonly IExamRepository _examRepo;
    private readonly IExamSessionRepository _sessionRepo;

    public ExamUseCase(IExamRepository examRepo, IExamSessionRepository sessionRepo)
    {
        _examRepo = examRepo;
        _sessionRepo = sessionRepo;
    }

    public async Task<List<ExamDto>> GetActiveExamsAsync()
    {
        var exams = await _examRepo.GetActiveExamsAsync();
        return exams.Select(e => new ExamDto
        {
            ExamId = e.ExamId,
            Title = e.Title,
            Description = e.Description,
            TimeLimitMin = e.TimeLimitMin,
            TopicName = e.Topic.NameMateria
        }).ToList();
    }

    public async Task<ExamDetailDto> GetExamByIdAsync(int examId)
    {
        var exam = await _examRepo.GetByIdWithQuestionsAsync(examId)
            ?? throw new Exception("Examen no encontrado");

        return new ExamDetailDto
        {
            ExamId = exam.ExamId,
            Title = exam.Title,
            TimeLimitMin = exam.TimeLimitMin,
            Questions = exam.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new QuestionDto
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType.ToString(),
                    Points = q.Points,
                    OrderIndex = q.OrderIndex,
                    Options = q.AnswerOptions
                        .OrderBy(o => o.OrderIndex)
                        .Select(o => new AnswerOptionDto
                        {
                            AnswerOptionId = o.AnswerOptionId,
                            OptionText = o.OptionText,
                            OrderIndex = o.OrderIndex
                        }).ToList()
                }).ToList()
        };
    }

    public async Task<ExamResultDto> SubmitExamAsync(SubmitExamDto submitDto)
    {
        var session = await _sessionRepo.GetByIdAsync(submitDto.SessionId)
            ?? throw new Exception("Sesión no encontrada");

        var exam = await _examRepo.GetByIdWithQuestionsAsync(session.ExamId)
            ?? throw new Exception("Examen no encontrado");

        decimal totalScore = 0;
        decimal maxScore = exam.Questions.Sum(q => q.Points);

        foreach (var answer in submitDto.Answers)
        {
            var question = exam.Questions.FirstOrDefault(q => q.QuestionId == answer.QuestionId);
            if (question == null) continue;

            var sessionAnswer = new ExamSessionAnswer
            {
                SessionId = submitDto.SessionId,
                QuestionId = answer.QuestionId,
                SelectedOption = answer.SelectedOptionId,
                OpenTextAnswer = answer.OpenTextAnswer
            };

            // Verificar respuesta automática (no aplica a OpenText)
            if (answer.SelectedOptionId.HasValue)
            {
                var correct = question.AnswerOptions
                    .FirstOrDefault(o => o.AnswerOptionId == answer.SelectedOptionId && o.IsCorrect);

                sessionAnswer.IsCorrect = correct != null;
                if (correct != null) totalScore += question.Points;
            }

            session.Answers.Add(sessionAnswer);
        }

        // Calcular resultado
        var percentage = maxScore > 0 ? (totalScore / maxScore) * 100 : 0;
        var isPassed = percentage >= exam.PassingScore;

        session.Status = "Completed";
        session.FinishedAt = DateTime.UtcNow;
        session.Result = new ExamResult
        {
            UserId = submitDto.UserId,
            ExamId = session.ExamId,
            TotalScore = totalScore,
            MaxScore = maxScore,
            Percentage = percentage,
            IsPassed = isPassed
        };

        await _sessionRepo.UpdateAsync(session);

        return new ExamResultDto
        {
            TotalScore = totalScore,
            MaxScore = maxScore,
            Percentage = percentage,
            IsPassed = isPassed,
            Message = isPassed ? "¡Felicidades, aprobaste!" : "No aprobaste, intenta de nuevo."
        };
    }
}