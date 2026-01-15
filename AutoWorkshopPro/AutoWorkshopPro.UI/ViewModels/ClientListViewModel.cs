using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;
using System.Linq;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ClientListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<Client> _clients;
        [ObservableProperty] private bool _isLoading;

        public ClientListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadClients();
        }

        private async void LoadClients()
        {
            IsLoading = true;
            // CORREÇÃO: Carrega apenas clientes ATIVOS (que não foram "excluídos")
            var list = await _unitOfWork.Clients.FindAsync(c => c.IsActive);
            Clients = new ObservableCollection<Client>(list);
            IsLoading = false;
        }

        [RelayCommand]
        public void NavigateToNewClient() => _navigationService.NavigateTo<ClientFormViewModel>();

        [RelayCommand]
        public void EditClient(Client client)
        {
            if (client == null) return;
            var formVm = App.Current.Services.GetService(typeof(ClientFormViewModel)) as ClientFormViewModel;
            formVm.LoadClient(client);
            _navigationService.CurrentView = formVm;
        }

        [RelayCommand]
        public async Task DeleteClient(Client client)
        {
            if (client == null) return;

            var result = MessageBox.Show($"Deseja remover o cliente '{client.Name}'?\nO historico de OS dele SERA MANTIDO, mas ele sumira desta lista.",
                                         "Confirmar Exclusao",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // CORREÇÃO: SOFT DELETE (Não apaga do banco, apenas inativa)
                    client.IsActive = false;
                    _unitOfWork.Clients.Update(client);
                    await _unitOfWork.CompleteAsync();

                    Clients.Remove(client); // Remove da tela

                    MessageBox.Show("Cliente removido com sucesso!");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Erro ao apagar: {ex.Message}");
                }
            }
        }

        [RelayCommand]
        public void BackToDashboard() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}