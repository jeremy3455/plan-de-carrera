using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class ExamSession
    {
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public int ExamId { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }
        public string Status { get; set; } = "InProgress";
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }

        // Navegación
        public User User { get; set; } = null!;
        public Exam Exam { get; set; } = null!;
        public ICollection<ExamSessionAnswer> Answers { get; set; } = new List<ExamSessionAnswer>();
        public ExamResult? Result { get; set; }
        public ICollection<ProctorEvent> ProctorEvents { get; set; } = new List<ProctorEvent>();
        public ProctorRecording? Recording { get; set; }

    }
}
