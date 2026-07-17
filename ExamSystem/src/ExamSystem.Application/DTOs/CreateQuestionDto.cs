using ExamSystem.Domain.Enums;
namespace ExamSystem.Application.DTOs;

public class CreateQuestionDto
{
    public int ExamId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public decimal Points { get; set; } = 1;
    public List<CreateAnswerOptionDto> Options { get; set; } = new();
}

public class CreateAnswerOptionDto
{
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}