using CRMdesktop.ViewModels.Pages;
using CRMdesktop.ViewModels.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace CRMdesktop.Infrastructure
{
    internal class DI
    {
        public static ServiceProvider _provider;

        public static void Init()
        {
            var builder = new ServiceCollection();
            builder.AddScoped<MainViewModel>();
            builder.AddScoped<EmployersViewModel>();
            builder.AddSingleton<Navigator>();
            builder.AddSingleton<Animator>();

            _provider = builder.BuildServiceProvider();
        }

        public MainViewModel MainViewModel => _provider.GetRequiredService<MainViewModel>();
        public EmployersViewModel EmployersViewModel => _provider.GetRequiredService<EmployersViewModel>();  
    }
}
