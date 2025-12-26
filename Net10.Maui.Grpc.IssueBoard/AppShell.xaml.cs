using Net10.Maui.Grpc.IssueBoard.Views;

namespace Net10.Maui.Grpc.IssueBoard
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute("detail", typeof(IssueDetailPage));
            Routing.RegisterRoute("edit", typeof(IssueEditPage));
            Routing.RegisterRoute("delete", typeof(IssueDeletePage));
            Routing.RegisterRoute("create", typeof(IssueCreatePage));
        }
    }
}
