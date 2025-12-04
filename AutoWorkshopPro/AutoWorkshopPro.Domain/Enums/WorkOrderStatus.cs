using System;
using System.Collections.Generic;
using System.Text;

namespace AutoWorkshopPro.Domain.Enums
{
    public enum WorkOrderStatus
    {
        Open = 0,         // Aberta
        InProgress = 1,   // Em Andamento
        WaitingParts = 2, // Aguardando Peças
        Finished = 3,     // Finalizada (Pronta)
        Paid = 4,         // Paga/Entregue
        Canceled = 99     // Cancelada
    }
}
