using Microsoft.Extensions.DependencyInjection;

namespace Net10.Maui.Grpc.IssueBoard
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}