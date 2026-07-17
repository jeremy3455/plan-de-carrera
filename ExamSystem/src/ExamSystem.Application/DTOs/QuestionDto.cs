using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class QuestionDto
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = string.Empty;
        public decimal Points { get; set; }
        public int OrderIndex { get; set; }
        public List<AnswerOptionDto> Options { get; set; } = new();
    }
}
