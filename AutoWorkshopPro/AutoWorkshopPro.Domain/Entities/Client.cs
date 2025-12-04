using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Domain.Entities
{
    public class Client : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string CPF_CNPJ { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Relacionamento: Um cliente tem muitos veículos
        public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
