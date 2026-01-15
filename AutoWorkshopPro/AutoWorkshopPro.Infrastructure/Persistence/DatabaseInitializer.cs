using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Application.Security;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AutoWorkshopPro.Infrastructure.Persistence
{
    public class DatabaseInitializer
    {
        private readonly AppDbContext _context;
        private readonly AutoWorkshopPro.Application.Security.PasswordHasher _hasher;

        public DatabaseInitializer(AppDbContext context)
        {
            _context = context;
            _hasher = new AutoWorkshopPro.Application.Security.PasswordHasher();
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
                    role: UserRole.Admin  // ← MUDOU AQUI
                );

                admin.PasswordHash = _hasher.HashPassword("admin123"); // ← MUDOU AQUI

                _context.Users.Add(admin);
                _context.SaveChanges();
            }
        }
    }
}