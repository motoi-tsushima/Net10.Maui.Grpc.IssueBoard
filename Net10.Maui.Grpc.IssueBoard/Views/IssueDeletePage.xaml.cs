using Net10.Maui.Grpc.IssueBoard.ViewModels;

namespace Net10.Maui.Grpc.IssueBoard.Views;

public partial class IssueDeletePage : ContentPage
{
    public IssueDeletePage(IssueDeleteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
