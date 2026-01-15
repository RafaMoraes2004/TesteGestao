using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class UserListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<User> _users = new();
        [ObservableProperty] private User? _selectedUser;
        [ObservableProperty] private string _searchText = "";
        [ObservableProperty] private bool _isLoading;

        public UserListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            _ = LoadUsersAsync();
        }

        [RelayCommand]
        public async Task LoadUsersAsync()
        {
            IsLoading = true;
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                Users = new ObservableCollection<User>(users.Where(u => u.IsActive).OrderBy(u => u.FullName));
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void CreateNew()
        {
            var formVm = App.Current.Services.GetService(typeof(UserFormViewModel)) as UserFormViewModel;
            _navigationService.NavigateTo<UserFormViewModel>();
        }

        [RelayCommand]
        public void Edit(User user)
        {
            var formVm = App.Current.Services.GetService(typeof(UserFormViewModel)) as UserFormViewModel;
            formVm?.LoadUser(user);
            _navigationService.NavigateTo<UserFormViewModel>();
        }

        [RelayCommand]
        public async Task Delete(User user)
        {
            var result = MessageBox.Show(
                $"Deseja realmente excluir o usuario '{user.FullName}'?",
                "Confirmacao",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                user.IsActive = false;
                _unitOfWork.Users.Update(user);
                await _unitOfWork.CompleteAsync();
                await LoadUsersAsync();
                MessageBox.Show("Usuario excluido com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            _ = SearchAsync();
        }

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadUsersAsync();
                return;
            }

            var all = await _unitOfWork.Users.GetAllAsync();
            var filtered = all.Where(u => u.IsActive &&
                (u.FullName.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) ||
                 u.Username.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase)));

            Users = new ObservableCollection<User>(filtered);
        }
    }
}