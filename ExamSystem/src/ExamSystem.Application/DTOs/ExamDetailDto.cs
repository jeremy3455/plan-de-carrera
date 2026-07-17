using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class ExamDetailDto
    {
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TimeLimitMin { get; set; }
        public List<QuestionDto> Questions { get; set; } = new();
    }
}
