using Net10.Maui.Grpc.IssueBoard.ViewModels;

namespace Net10.Maui.Grpc.IssueBoard.Views;

public partial class IssueEditPage : ContentPage
{
    public IssueEditPage(IssueEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
