using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class ExamSessionAnswer
    {
        public int AnswerId { get; set; }
        public int SessionId { get; set; }
        public int QuestionId { get; set; }
        public int? SelectedOption { get; set; }
        public string? OpenTextAnswer { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ExamSession Session { get; set; } = null!;
        public Question Question { get; set; } = null!;
        public AnswerOption? AnswerOption { get; set; }

    }
}
