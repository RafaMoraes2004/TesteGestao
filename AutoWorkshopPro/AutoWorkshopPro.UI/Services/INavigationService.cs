using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AutoWorkshopPro.UI.Services
{
    public interface INavigationService : INotifyPropertyChanged
    {
        ObservableObject CurrentView { get; set; }
        void NavigateTo<T>() where T : ObservableObject;
    }
}
