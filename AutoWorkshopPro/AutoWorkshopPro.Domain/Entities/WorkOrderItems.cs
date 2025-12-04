using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Domain.Entities
{
    // Peça utilizada na OS
    public class WorkOrderPart : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public virtual WorkOrder WorkOrder { get; set; }

        public int PartId { get; set; }
        public virtual Part Part { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Preço congelado no momento da venda
        public decimal TotalValue => Quantity * UnitPrice;
    }

    // Serviço realizado na OS
    public class WorkOrderService : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public virtual WorkOrder WorkOrder { get; set; }

        public int ServiceId { get; set; }
        public virtual Service Service { get; set; }

        public string MechanicNotes { get; set; } = string.Empty;
        public decimal Price { get; set; } // Preço cobrado (pode diferir do base)
    }
}
