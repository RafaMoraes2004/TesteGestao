using System;
using System.Linq;
using System.Threading.Tasks;
using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.Application.Security; // ← MUDOU AQUI
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PasswordHasher _passwordHasher;
        private User? _currentUser;

        public UserService(IUnitOfWork unitOfWork, PasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            try
            {
                var users = await _unitOfWork.Users.FindAsync(u => u.Username == username && u.IsActive);
                var user = users.FirstOrDefault();

                if (user == null)
                {
                    return new LoginResult { Success = false, Message = "Usuário não encontrado." };
                }

                if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
                {
                    return new LoginResult { Success = false, Message = "Senha incorreta." };
                }

                _currentUser = user;
                return new LoginResult { Success = true, Message = "Login realizado com sucesso!", User = user };
            }
            catch (Exception ex)
            {
                return new LoginResult { Success = false, Message = $"Erro: {ex.Message}" };
            }
        }

        public async Task<bool> CreateUserAsync(string username, string password, string fullName, UserRole role)
        {
            try
            {
                var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Username == username);
                if (existingUsers.Any())
                    return false;

                var user = new User(username, fullName, role)
                {
                    PasswordHash = _passwordHasher.HashPassword(password)
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Task<User?> GetCurrentUserAsync()
        {
            return Task.FromResult(_currentUser);
        }
    }
}