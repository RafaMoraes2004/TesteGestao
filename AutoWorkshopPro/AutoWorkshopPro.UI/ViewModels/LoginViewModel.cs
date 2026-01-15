using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Controls;
using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.UI.Services;
using AutoWorkshopPro.Infrastructure.Services;
using System.Threading.Tasks;
using System;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IUserService _userService;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private string _username = "admin";
        [ObservableProperty] private string _errorMessage;
        [ObservableProperty] private bool _hasError;
        [ObservableProperty] private bool _isLoading;

        public LoginViewModel(IUserService userService, INavigationService navigationService)
        {
            _userService = userService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        public async Task Login(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            var password = passwordBox?.Password;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Preencha todos os campos.";
                HasError = true;
                return;
            }

            IsLoading = true;
            HasError = false;

            try
            {
                var result = await _userService.LoginAsync(Username, password);

                if (result.Success && result.User != null)
                {
                    // Armazena o usuário logado na sessão
                    SessionService.Instance.SetUser(result.User);

                    // Navega para o Dashboard
                    _navigationService.NavigateTo<DashboardViewModel>();
                }
                else
                {
                    ErrorMessage = result.Message;
                    HasError = true;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erro: " + ex.Message;
                HasError = true;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}