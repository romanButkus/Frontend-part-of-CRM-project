using CRMdesktop.Infrastructure;
using System.Windows;

namespace CRMdesktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DI.Init();
    }
}

