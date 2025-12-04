using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AutoWorkshopPro.UI.Services
{
    public interface INavigationService
    {
        ObservableObject CurrentView { get; set; }
        void NavigateTo<T>() where T : ObservableObject;
    }
}
