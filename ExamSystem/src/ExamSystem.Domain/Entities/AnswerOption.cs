using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class AnswerOption
    {
        public int AnswerOptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
        public int OrderIndex { get; set; } = 0;

        // Navegación
        public Question Question { get; set; } = null!;

    }
}
