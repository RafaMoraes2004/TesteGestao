using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Windows.Controls;
using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.UI.Services;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IUserService _userService;
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _username = "admin"; // Valor padrão pra facilitar teste

        [ObservableProperty]
        private string _errorMessage;

        [ObservableProperty]
        private bool _hasError;

        [ObservableProperty]
        private bool _isLoading;

        public LoginViewModel(IUserService userService, INavigationService navigationService)
        {
            _userService = userService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        public async Task Login(object parameter)
        {
            // O PasswordBox não suporta Binding direto por segurança, passamos como parâmetro
            var passwordBox = parameter as PasswordBox;
            var password = passwordBox?.Password;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Preencha usuário e senha.");
                return;
            }

            IsLoading = true;
            HasError = false;

            try
            {
                var result = await _userService.LoginAsync(Username, password);

                if (result.Success)
                {
                    // NAVEGAR PARA DASHBOARD
                    _navigationService.NavigateTo<DashboardViewModel>();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Erro de conexão: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }
    }
}