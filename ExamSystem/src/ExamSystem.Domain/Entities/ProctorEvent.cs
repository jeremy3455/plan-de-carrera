using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class ProctorEvent
    {
        public int EventId { get; set; }
        public int SessionId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ExamSession Session { get; set; } = null!;

    }
}
