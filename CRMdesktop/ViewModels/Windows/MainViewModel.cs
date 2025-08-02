using CRMdesktop.Infrastructure;
using CRMdesktop.Views.Pages;
using System.Windows;
using System.Windows.Input;

namespace CRMdesktop.ViewModels.Windows
{
    internal class MainViewModel : Notifier
    {
        public Navigator Navigator { get; set; }

        public MainViewModel(Navigator navigator)
        {
            Navigator = navigator;
        }

        public ICommand CloseAppCommand => new Command(x => App.Current.Shutdown());
        public ICommand MaximizeWindowCommand => new Command(x =>
        {
            App.Current.MainWindow.WindowState = App.Current.MainWindow.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        });
        public ICommand MinimizeWindowCommand => new Command(x => App.Current.MainWindow.WindowState = WindowState.Minimized);
        public ICommand NavigateToEmployersPage => new Command(x => Navigator.Navigate(new Employers()));
        public ICommand NavigateToOutletsPage => new Command(x => Navigator.Navigate(new Outlets()));
    }
}
