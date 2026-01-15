using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Application.Security;
using AutoWorkshopPro.UI.Services;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class UserFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private readonly PasswordHasher _passwordHasher;
        private User? _editingUser;

        [ObservableProperty] private string _title = "Novo Usuario";
        [ObservableProperty] private string _username = "";
        [ObservableProperty] private string _fullName = "";
        [ObservableProperty] private UserRole _selectedRole = UserRole.Recepcao;
        [ObservableProperty] private bool _isEditMode;
        [ObservableProperty] private bool _isPasswordVisible;

        public ObservableCollection<UserRole> AvailableRoles { get; } = new()
        {
            UserRole.Admin,
            UserRole.Mecanico,
            UserRole.Recepcao
        };

        public UserFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService, PasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            _passwordHasher = passwordHasher;
        }

        public void LoadUser(User user)
        {
            _editingUser = user;
            Title = $"Editar Usuario: {user.FullName}";
            Username = user.Username;
            FullName = user.FullName;
            SelectedRole = user.Role;
            IsEditMode = true;
        }

        [RelayCommand]
        public async Task Save(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(FullName))
                {
                    MessageBox.Show("Preencha todos os campos obrigatorios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string? password = null;

                if (!IsEditMode)
                {
                    // Modo criação: senha é obrigatória
                    var passwordBox = parameter as PasswordBox;
                    password = passwordBox?.Password;

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        MessageBox.Show("A senha e obrigatoria para novos usuarios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (password.Length < 4)
                    {
                        MessageBox.Show("A senha deve ter no minimo 4 caracteres.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Verificar se username já existe
                    var existing = await _unitOfWork.Users.FindAsync(u => u.Username == Username);
                    if (existing.Any())
                    {
                        MessageBox.Show("Este nome de usuario ja existe.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _editingUser = new User(Username, FullName, SelectedRole)
                    {
                        PasswordHash = _passwordHasher.HashPassword(password)
                    };

                    await _unitOfWork.Users.AddAsync(_editingUser);
                }
                else
                {
                    // Modo edição
                    if (_editingUser == null) return;

                    _editingUser.FullName = FullName;
                    _editingUser.Role = SelectedRole;

                    // Se forneceu nova senha, atualizar
                    if (parameter is PasswordBox passwordBox)
                    {
                        password = passwordBox.Password;
                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            if (password.Length < 4)
                            {
                                MessageBox.Show("A senha deve ter no minimo 4 caracteres.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                            _editingUser.PasswordHash = _passwordHasher.HashPassword(password);
                        }
                    }

                    _unitOfWork.Users.Update(_editingUser);
                }

                await _unitOfWork.CompleteAsync();
                MessageBox.Show("Usuario salvo com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                _navigationService.NavigateTo<UserListViewModel>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public void Cancel()
        {
            _navigationService.NavigateTo<UserListViewModel>();
        }
    }
}