using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class AnswerOptionDto
    {
        public int AnswerOptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        // IsCorrect NO se envía al estudiante
    }
}
