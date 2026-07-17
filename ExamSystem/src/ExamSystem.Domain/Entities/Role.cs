using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class Role
    {
        public int RolesId { get; set; }
        public string DataName { get; set; } = string.Empty;
        public string? DataDesp { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }
}
