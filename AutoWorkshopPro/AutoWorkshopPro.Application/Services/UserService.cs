using System;
using System.Linq;
using System.Threading.Tasks;
using AutoWorkshopPro.Application.DTOs;
using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Domain.Interfaces;
// Nota: Em um cenário ideal, a lógica de hash estaria abstraída em uma interface IPasswordHasher no Core,
// mas para simplificar, usaremos a verificação direta aqui ou assumiremos que o Infrastructure injeta.
// Vamos usar o BCrypt diretamente aqui também para facilitar.

namespace AutoWorkshopPro.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResultDto> LoginAsync(string username, string password)
        {
            // Busca usuário (usando o método FindAsync genérico)
            var users = await _unitOfWork.Users.FindAsync(u => u.Username == username && u.IsActive);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return new LoginResultDto { Success = false, Message = "Usuário não encontrado." };
            }

            // Verifica Senha (BCrypt)
            // Precisamos adicionar o pacote BCrypt.Net-Next no projeto Application também
            // ou injetar um serviço. Vamos assumir instalação do pacote.
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return new LoginResultDto { Success = false, Message = "Senha incorreta." };
            }

            return new LoginResultDto
            {
                Success = true,
                Message = "Login realizado com sucesso.",
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Profile = user.Profile.ToString()
                }
            };
        }

        public async Task RegisterUserAsync(string username, string password, string fullName, string profileName)
        {
            // Verifica duplicidade
            var existing = await _unitOfWork.Users.FindAsync(u => u.Username == username);
            if (existing.Any()) throw new Exception("Usuário já existe.");

            // Converte string para Enum
            if (!Enum.TryParse<UserProfile>(profileName, true, out var profileEnum))
            {
                profileEnum = UserProfile.Mechanic; // Padrão
            }

            // Cria entidade
            var newUser = new User(username, fullName, profileEnum);
            newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

            await _unitOfWork.Users.AddAsync(newUser);
            await _unitOfWork.CompleteAsync();
        }
    }
}