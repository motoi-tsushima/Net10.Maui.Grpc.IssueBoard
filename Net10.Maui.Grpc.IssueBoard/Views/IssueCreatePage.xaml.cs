using Net10.Maui.Grpc.IssueBoard.ViewModels;

namespace Net10.Maui.Grpc.IssueBoard.Views;

public partial class IssueCreatePage : ContentPage
{
    public IssueCreatePage(IssueCreateViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
