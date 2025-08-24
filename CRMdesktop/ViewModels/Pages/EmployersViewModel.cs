using CRMdesktop.Infrastructure;

namespace CRMdesktop.ViewModels.Pages
{
    public class EmployersViewModel : Notifier
    {
        public List<int> Ints { get; set; } = [ 1, 2, 3 ];
    }
}
