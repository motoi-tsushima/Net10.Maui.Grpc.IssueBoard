using Net10.Maui.Grpc.IssueBoard.ViewModels;

namespace Net10.Maui.Grpc.IssueBoard.Views;

public partial class IssueDetailPage : ContentPage
{
    public IssueDetailPage(IssueDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
