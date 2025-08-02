using System.Windows;
using System.Windows.Input;

namespace CRMdesktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
            InitializeComponent();
    }

    private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }
}