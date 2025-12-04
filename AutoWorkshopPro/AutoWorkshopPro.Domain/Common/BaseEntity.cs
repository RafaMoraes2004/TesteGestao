using System;
using System.Collections.Generic;
using System.Text;

namespace AutoWorkshopPro.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; protected set; }
        public bool IsActive { get; set; } = true;

        public void SetUpdated()
        {
            UpdatedAt = DateTime.Now;
        }
    }
}
