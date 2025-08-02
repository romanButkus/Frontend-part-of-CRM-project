using System.Windows.Controls;

namespace CRMdesktop.Infrastructure
{
    internal class Navigator
    {
        public Frame Frame { get; private set; }

        public Navigator()
        {
            Frame = new Frame();
        }

        public void Navigate(Page page)
        {
            Frame.Navigate(page);
        }
    }
}
