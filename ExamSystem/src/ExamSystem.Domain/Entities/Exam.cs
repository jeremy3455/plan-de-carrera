using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class Exam
    {
        public int ExamId { get; set; }
        public int TopicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TimeLimitMin { get; set; } = 60;
        public decimal PassingScore { get; set; } = 60;
        public bool IsActive { get; set; } = true;
        public int CreatedByUser { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navegación
        public Topic Topic { get; set; } = null!;
        public User CreatedBy { get; set; } = null!;
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<ExamSession> Sessions { get; set; } = new List<ExamSession>();

    }
}
