using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs;

public class SubmitExamDto
{
    public int SessionId { get; set; }
    public int UserId { get; set; }
    public List<AnswerSubmitDto> Answers { get; set; } = new();
}

public class AnswerSubmitDto
{
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public string? OpenTextAnswer { get; set; }
}
