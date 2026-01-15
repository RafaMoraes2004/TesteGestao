using System.Threading.Tasks;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.Application.Interfaces
{
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public User? User { get; set; }
    }

    public interface IUserService
    {
        Task<LoginResult> LoginAsync(string username, string password);
        Task<bool> CreateUserAsync(string username, string password, string fullName, UserRole role);
        Task<User?> GetCurrentUserAsync();
    }
}