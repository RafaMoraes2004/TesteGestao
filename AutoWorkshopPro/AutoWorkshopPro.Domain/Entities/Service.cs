using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Domain.Entities
{
    public class Service : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
    }
}
