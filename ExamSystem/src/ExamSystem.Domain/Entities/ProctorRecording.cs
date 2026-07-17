using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class ProctorRecording
    {
        public int RecordingId { get; set; }
        public int SessionId { get; set; }
        public string StorageUrl { get; set; } = string.Empty;
        public int? FileSizeKB { get; set; }
        public int? DurationSec { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ExamSession Session { get; set; } = null!;

    }
}
