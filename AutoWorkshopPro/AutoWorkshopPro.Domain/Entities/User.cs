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
        
        // NOVO: UserRole para ACL (não UserProfile)
        public UserRole Role { get; set; } = UserRole.Recepcao;

        public User() { } // Necessário para o EF Core

        public User(string username, string fullName, UserRole role)
        {
            Username = username;
            FullName = fullName;
            Role = role;
            IsActive = true;
        }

        // Métodos de Verificação de Permissão
        public bool CanAccessReports() => Role == UserRole.Admin;
        public bool CanAccessStock() => Role == UserRole.Admin || Role == UserRole.Mecanico;
        public bool CanManageClients() => Role == UserRole.Admin || Role == UserRole.Recepcao;
        public bool CanManageWorkOrders() => true; // Todos podem ver OS
    }
}
