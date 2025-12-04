using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net;
using System.Windows;
using System.Xml.Linq;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ClientFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        private Client _editingClient; // Cliente original (se for edição)

        [ObservableProperty] private string _title = "Novo Cliente";
        [ObservableProperty] private string _name;
        [ObservableProperty] private string _cpfCnpj;
        [ObservableProperty] private string _phone;
        [ObservableProperty] private string _email;
        [ObservableProperty] private string _address;

        public ClientFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
        }

        public void LoadClient(Client client)
        {
            _editingClient = client;
            Title = "Editar Cliente";

            // Preenche os campos
            Name = client.Name;
            CpfCnpj = client.CPF_CNPJ;
            Phone = client.Phone;
            Email = client.Email;
            Address = client.Address;
        }

        [RelayCommand]
        public async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
            {
                MessageBox.Show("Nome e Telefone são obrigatórios.");
                return;
            }

            if (_editingClient == null)
            {
                // MODO CRIAÇÃO
                var newClient = new Client
                {
                    Name = Name,
                    CPF_CNPJ = CpfCnpj ?? "",
                    Phone = Phone,
                    Email = Email ?? "",
                    Address = Address ?? ""
                };
                await _unitOfWork.Clients.AddAsync(newClient);
            }
            else
            {
                // MODO EDIÇÃO
                _editingClient.Name = Name;
                _editingClient.CPF_CNPJ = CpfCnpj;
                _editingClient.Phone = Phone;
                _editingClient.Email = Email;
                _editingClient.Address = Address;

                _unitOfWork.Clients.Update(_editingClient);
            }

            await _unitOfWork.CompleteAsync();
            MessageBox.Show("Cliente salvo com sucesso!");

            // Volta para a lista
            _navigationService.NavigateTo<ClientListViewModel>();
        }

        [RelayCommand]
        public void Cancel()
        {
            _navigationService.NavigateTo<ClientListViewModel>();
        }
    }
}