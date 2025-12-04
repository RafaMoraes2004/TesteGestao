using System;
using System.Collections.Generic;
using System.Text;

namespace AutoWorkshopPro.Application.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Profile { get; set; } = string.Empty;
    }
}