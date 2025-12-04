using System;
using System.Collections.Generic;
using System.Text;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Domain.Entities
{
    public class Part : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // SKU ou Código de barras
        public decimal CostPrice { get; set; }
        public decimal SellPrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }

        public void DebitStock(int quantity)
        {
            if (StockQuantity - quantity < 0)
                throw new InvalidOperationException($"Estoque insuficiente para a peça {Name}. Disponível: {StockQuantity}");

            StockQuantity -= quantity;
            SetUpdated();
        }

        public void CreditStock(int quantity)
        {
            StockQuantity += quantity;
            SetUpdated();
        }
    }
}
