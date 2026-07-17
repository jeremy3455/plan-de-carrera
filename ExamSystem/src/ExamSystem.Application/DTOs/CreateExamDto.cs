using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Domain.Enums;

namespace ExamSystem.Application.DTOs
{
    public class CreateExamDto
    {
        public int TopicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TimeLimitMin { get; set; } = 60;
        public decimal PassingScore { get; set; } = 60;
    }   
}
