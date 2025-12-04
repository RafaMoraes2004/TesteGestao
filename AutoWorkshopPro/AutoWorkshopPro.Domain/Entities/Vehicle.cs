using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Domain.Entities
{
    public class Vehicle : BaseEntity
    {
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }

        public string Brand { get; set; } = string.Empty; // Marca (Fiat)
        public string Model { get; set; } = string.Empty; // Modelo (Uno)
        public string Plate { get; set; } = string.Empty; // Placa
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
