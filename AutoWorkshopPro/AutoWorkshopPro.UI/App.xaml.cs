using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using AutoWorkshopPro.Infrastructure.Persistence;
using AutoWorkshopPro.Infrastructure.Persistence.Repositories;
using AutoWorkshopPro.Infrastructure.Services;
using AutoWorkshopPro.Infrastructure.Security;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.Application.Services;
using AutoWorkshopPro.UI.Services;
using AutoWorkshopPro.UI.ViewModels;
using AutoWorkshopPro.UI.Views;
using WpfApplication = System.Windows.Application;

namespace AutoWorkshopPro.UI
{
    public partial class App : WpfApplication
    {
        public new static App Current => (App)WpfApplication.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            Services = ConfigureServices();
            this.InitializeComponent();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Infra
            services.AddDbContext<AppDbContext>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<PasswordHasher>();
            services.AddTransient<DatabaseInitializer>();
            services.AddTransient<BackupService>();

            // Application
            services.AddTransient<IUserService, UserService>();

            // UI Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<Func<Type, CommunityToolkit.Mvvm.ComponentModel.ObservableObject>>(provider => viewModelType => 
                (CommunityToolkit.Mvvm.ComponentModel.ObservableObject)provider.GetRequiredService(viewModelType));

            // ViewModels - AQUI ESTÃO OS REGISTROS QUE FALTAVAM
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<DashboardViewModel>();
            
            // Clientes
            services.AddTransient<ClientListViewModel>();
            services.AddTransient<ClientFormViewModel>();
            
            // Veículos e Peças
            services.AddTransient<VehicleListViewModel>();
            services.AddTransient<VehicleFormViewModel>();
            services.AddTransient<PartListViewModel>();
            services.AddTransient<PartFormViewModel>();
            
            // Ordens de Serviço (OS)
            services.AddTransient<WorkOrderListViewModel>();
            services.AddTransient<WorkOrderFormViewModel>();

            // Janela Principal
            services.AddSingleton<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);

    try
    {
        var dbInit = Services.GetRequiredService<DatabaseInitializer>();
        dbInit.Initialize();

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
    catch (Exception ex)
    {
        // ISSO VAI MOSTRAR O ERRO NA TELA SE O APP CRASHAR
        MessageBox.Show($"ERRO: {ex.Message}\n\n{ex.InnerException?.Message}");
        Current.Shutdown();
    }
}
    }
}