using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Entities
{
    public class UserRole
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public int RolesId { get; set; }

        // Navegación
        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;

    }
}
