using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class ExamResultDto
    {
        public decimal TotalScore { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
