using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AutoWorkshopPro.Application.DTOs;

namespace AutoWorkshopPro.Application.Interfaces
{
    public interface IUserService
    {
        Task<LoginResultDto> LoginAsync(string username, string password);
        Task RegisterUserAsync(string username, string password, string fullName, string profile);
    }
}