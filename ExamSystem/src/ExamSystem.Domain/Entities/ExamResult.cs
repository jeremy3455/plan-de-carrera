using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class ExamResult
    {
        public int ResultId { get; set; }
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public int ExamId { get; set; }
        public decimal TotalScore { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ExamSession Session { get; set; } = null!;
        public User User { get; set; } = null!;
        public Exam Exam { get; set; } = null!;

    }
}
