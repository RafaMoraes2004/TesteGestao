using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Infrastructure.Persistence.Repositories;
using System.Threading.Tasks;

namespace AutoWorkshopPro.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // CORREÇÃO: Adicionado '?' para permitir nulo inicial
        private IRepository<User>? _users;
        private IRepository<Client>? _clients;
        private IRepository<Vehicle>? _vehicles;
        private IRepository<Part>? _parts;
        private IRepository<Service>? _services;
        private IRepository<WorkOrder>? _workOrders;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRepository<User> Users => _users ??= new Repository<User>(_context);
        public IRepository<Client> Clients => _clients ??= new Repository<Client>(_context);
        public IRepository<Vehicle> Vehicles => _vehicles ??= new Repository<Vehicle>(_context);
        public IRepository<Part> Parts => _parts ??= new Repository<Part>(_context);
        public IRepository<Service> Services => _services ??= new Repository<Service>(_context);
        public IRepository<WorkOrder> WorkOrders => _workOrders ??= new Repository<WorkOrder>(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // Se precisar de dispose
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}