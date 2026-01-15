using AutoWorkshopPro.Domain.Entities; // Importando as entidades corrigidas
using System.Threading.Tasks;

namespace AutoWorkshopPro.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<User> Users { get; }
        IRepository<Client> Clients { get; }
        IRepository<Vehicle> Vehicles { get; }
        IRepository<Part> Parts { get; }
        IRepository<Service> Services { get; }
        IRepository<WorkOrder> WorkOrders { get; }
        IRepository<WorkOrderPart> WorkOrderParts { get; }
        IRepository<WorkOrderService> WorkOrderServices { get; }
        Task<int> CompleteAsync();
    }
}