using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GrpcClient.IssueBoard;
using Net10.Maui.Grpc.IssueBoard.Helpers;

namespace Net10.Maui.Grpc.IssueBoard.ViewModels;

public class IssueDetailViewModel : INotifyPropertyChanged, IQueryAttributable
{
    private readonly IssueServiceClient _client;
    private IssueDto? _issue;
    private bool _isLoading;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public string AuthorName => _issue?.AuthorName ?? string.Empty;
    public string CreatedAt => _issue?.CreatedAt.ToDateTime().ToString("yyyy/MM/dd HH:mm:ss") ?? string.Empty;
    public string Category => _issue?.Category ?? string.Empty;
    public string Title => _issue?.Title ?? string.Empty;
    public string Description => _issue?.Description ?? string.Empty;
    public string StatusText => _issue != null ? IssueStatusHelper.GetStatusText(_issue.Status) : string.Empty;
    public string Resolution => _issue?.Resolution ?? string.Empty;
    public string ResolverName => _issue?.ResolverName ?? string.Empty;
    public string ResolvedAt => _issue?.ResolvedAt?.ToDateTime().ToString("yyyy/MM/dd HH:mm:ss") ?? string.Empty;

    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand BackCommand { get; }

    public IssueDetailViewModel(IssueServiceClient client)
    {
        _client = client;
        EditCommand = new Command(async () => await NavigateToEditAsync());
        DeleteCommand = new Command(async () => await NavigateToDeleteAsync());
        BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("id") && int.TryParse(query["id"].ToString(), out int id))
        {
            _ = LoadIssueAsync(id);
        }
    }

    private async Task LoadIssueAsync(int id)
    {
        try
        {
            IsLoading = true;
            _issue = await _client.GetIssueByIdAsync(id);
            OnPropertyChanged(nameof(AuthorName));
            OnPropertyChanged(nameof(CreatedAt));
            OnPropertyChanged(nameof(Category));
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(Resolution));
            OnPropertyChanged(nameof(ResolverName));
            OnPropertyChanged(nameof(ResolvedAt));
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("ÉGÉâÅ[", $"â€ëËÇÃì«Ç›çûÇ›Ç…é∏îsÇµÇ‹ÇµÇΩ: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task NavigateToEditAsync()
    {
        if (_issue != null)
        {
            await Shell.Current.GoToAsync($"edit?id={_issue.Id}");
        }
    }

    private async Task NavigateToDeleteAsync()
    {
        if (_issue != null)
        {
            await Shell.Current.GoToAsync($"delete?id={_issue.Id}");
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
