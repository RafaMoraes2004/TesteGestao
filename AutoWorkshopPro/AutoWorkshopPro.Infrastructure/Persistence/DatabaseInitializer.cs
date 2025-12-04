using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AutoWorkshopPro.Infrastructure.Persistence
{
    public class DatabaseInitializer
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher _hasher;

        public DatabaseInitializer(AppDbContext context)
        {
            _context = context;
            _hasher = new PasswordHasher();
        }

        public void Initialize()
        {
            // Aplica migrações pendentes e cria o banco se não existir
            _context.Database.Migrate();

            // Seed Admin User
            if (!_context.Users.Any())
            {
                var admin = new User(
                    username: "admin",
                    fullName: "Administrador do Sistema",
                    profile: UserProfile.Admin
                );

                admin.PasswordHash = _hasher.Hash("admin123"); // Senha padrão

                _context.Users.Add(admin);
                _context.SaveChanges();
            }
        }
    }
}
