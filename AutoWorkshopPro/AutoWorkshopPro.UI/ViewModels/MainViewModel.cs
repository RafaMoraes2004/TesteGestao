using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using AutoWorkshopPro.UI.Services;

namespace AutoWorkshopPro.UI.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        public INavigationService NavigationService => _navigationService;

        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            // Inicia na tela de Login
            _navigationService.NavigateTo<LoginViewModel>();
        }
    }
}