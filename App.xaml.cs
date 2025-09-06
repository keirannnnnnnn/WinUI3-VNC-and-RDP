using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Windows_VNC_and_RDP_1
{
    public partial class App : Application
    {
        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            var window = new MainWindow();
            window.Activate();
        }
    }
}