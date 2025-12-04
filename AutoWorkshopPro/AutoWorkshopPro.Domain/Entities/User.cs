using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserProfile Profile { get; set; }

        public User() { } // Necessário para o EF Core

        public User(string username, string fullName, UserProfile profile)
        {
            Username = username;
            FullName = fullName;
            Profile = profile;
            IsActive = true;
        }
    }
}
