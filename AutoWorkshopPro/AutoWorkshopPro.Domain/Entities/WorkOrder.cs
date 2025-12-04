using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.Domain.Entities
{
    public class WorkOrder : BaseEntity
    {
        public int VehicleId { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        public string Observations { get; set; } = string.Empty;
        public string DefectReported { get; set; } = string.Empty; // Defeito relatado pelo cliente

        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;

        public DateTime? FinishedDate { get; set; }

        public decimal Discount { get; set; }
        public decimal TotalAmount { get; private set; } // Calculado

        public virtual ICollection<WorkOrderPart> Parts { get; set; } = new List<WorkOrderPart>();
        public virtual ICollection<WorkOrderService> Services { get; set; } = new List<WorkOrderService>();

        public void CalculateTotal()
        {
            decimal partsTotal = Parts.Sum(p => p.TotalValue);
            decimal servicesTotal = Services.Sum(s => s.Price);

            TotalAmount = (partsTotal + servicesTotal) - Discount;
            if (TotalAmount < 0) TotalAmount = 0;
        }

        public void FinalizeOrder()
        {
            if (Status == WorkOrderStatus.Finished || Status == WorkOrderStatus.Canceled)
                throw new InvalidOperationException("OS já está fechada.");

            Status = WorkOrderStatus.Finished;
            FinishedDate = DateTime.Now;
            SetUpdated();
        }
    }
}
