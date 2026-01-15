using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.Infrastructure.Services
{
    public class SessionService
    {
        private static SessionService? _instance;
        public static SessionService Instance => _instance ??= new SessionService();

        public User? CurrentUser { get; private set; }
        public UserRole CurrentRole => CurrentUser?.Role ?? UserRole.Recepcao;

        private SessionService() { }

        public void SetUser(User user)
        {
            CurrentUser = user;
        }

        public void ClearSession()
        {
            CurrentUser = null;
        }

        // Verificações de Permissão
        public bool CanAccessReports() => CurrentUser?.CanAccessReports() ?? false;
        public bool CanAccessStock() => CurrentUser?.CanAccessStock() ?? false;
        public bool CanManageClients() => CurrentUser?.CanManageClients() ?? false;
        public bool CanManageWorkOrders() => CurrentUser?.CanManageWorkOrders() ?? false;
    }
}