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
            builder.AddSingleton<Navigator>();

            _provider = builder.BuildServiceProvider();
        }

        public MainViewModel MainViewModel => _provider.GetRequiredService<MainViewModel>();
    }
}
