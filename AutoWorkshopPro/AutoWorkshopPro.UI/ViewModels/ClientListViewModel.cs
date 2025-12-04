using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ClientListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        // Lista observável: se adicionar item aqui, aparece na tela automaticamente
        [ObservableProperty]
        private ObservableCollection<Client> _clients;

        [ObservableProperty]
        private bool _isLoading;

        public ClientListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadClients();
        }

        private async void LoadClients()
        {
            IsLoading = true;
            var list = await _unitOfWork.Clients.GetAllAsync();
            Clients = new ObservableCollection<Client>(list);
            IsLoading = false;
        }

        [RelayCommand]
        public void NavigateToNewClient()
        {
            // Vai para a tela de formulário (passando null pois é criação)
            _navigationService.NavigateTo<ClientFormViewModel>();
        }

        [RelayCommand]
        public void EditClient(Client client)
        {
            if (client == null) return;

            // Navega para o formulário injetando o cliente selecionado
            // Nota: Precisaremos ajustar o NavigationService para suportar passagem de parâmetros
            // ou usar um "Estado Compartilhado". Para simplificar, vamos instanciar o VM manualmente aqui
            // ou usar um truque simples: Definir o cliente no próximo VM.

            var formVm = App.Current.Services.GetService(typeof(ClientFormViewModel)) as ClientFormViewModel;
            formVm.LoadClient(client);

            _navigationService.CurrentView = formVm;
        }

        [RelayCommand]
        public void BackToDashboard()
        {
            _navigationService.NavigateTo<DashboardViewModel>();
        }
    }
}