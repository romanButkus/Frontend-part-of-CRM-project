using CRMdesktop.Infrastructure;
using CRMdesktop.Views.Pages;
using MaterialDesignThemes.Wpf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CRMdesktop.ViewModels.Windows
{
    public class MainViewModel : Notifier
    {
        public Navigator Navigator { get; set; }

        public MainViewModel(Navigator navigator)
        {
            Navigator = navigator;
        }

        public ICommand CloseAppCommand => new Command(x => Animator.Close(x as Border));
        public ICommand MaximizeWindowCommand => new Command(x => Animator.Maximize(x as Border, App.Current.MainWindow));
        public ICommand MinimizeWindowCommand => new Command(x => Animator.Minimize(x as Border, App.Current.MainWindow));
        public ICommand NavigateToEmployersPage => new Command(x => Navigator.Navigate(new Employers()));
        public ICommand NavigateToOutletsPage => new Command(x => Navigator.Navigate(new Outlets()));
        public ICommand NavigateToSettingsPage => new Command(x => Navigator.Navigate(new Settings()));
        public ICommand ChangeThemeCommand => new Command(x =>
        {
            var resources = App.Current.Resources.MergedDictionaries;

            var dark = resources.FirstOrDefault(x => x.Source != null && x.Source.ToString().Contains("DarkTheme"));
            var light = resources.FirstOrDefault(x => x.Source != null && x.Source.ToString().Contains("LightTheme"));

            if (dark != null)
            {
                resources.Remove(dark);
                resources.Add(new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Styles/LightTheme/Controls/Buttons/LightThemeButtons.xaml")
                });
            }else if (light != null)
            {
                resources.Remove(light);
                resources.Add(new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Styles/DarkTheme/Controls/Buttons/DarkThemeButtons.xaml")
                });
            }
        });

    }
}
