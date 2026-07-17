using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Application.DTOs
{
    public class LoginResultDto
    {
        public bool RequiresOtp { get; set; }
        public string? Token { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
    }
}
