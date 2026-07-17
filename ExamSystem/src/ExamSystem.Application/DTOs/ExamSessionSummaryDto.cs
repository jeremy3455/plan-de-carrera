using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class ExamSessionSummaryDto
    {
        public int SessionId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal? Percentage { get; set; }
        public bool? IsPassed { get; set; }
        public int SuspiciousEvents { get; set; }
        public DateTime StartedAt { get; set; }
    }
}
