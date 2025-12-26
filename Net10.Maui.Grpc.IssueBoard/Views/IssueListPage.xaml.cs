using Net10.Maui.Grpc.IssueBoard.ViewModels;

namespace Net10.Maui.Grpc.IssueBoard.Views;

public partial class IssueListPage : ContentPage
{
    private readonly IssueListViewModel _viewModel;

    public IssueListPage(IssueListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}
