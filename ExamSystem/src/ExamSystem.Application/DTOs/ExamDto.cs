using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class ExamDto
    {
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TimeLimitMin { get; set; }
        public string TopicName { get; set; } = string.Empty;
    }
}
