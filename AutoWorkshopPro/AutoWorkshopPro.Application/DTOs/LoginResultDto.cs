using System;
using System.Collections.Generic;
using System.Text;

namespace AutoWorkshopPro.Application.DTOs
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }
}