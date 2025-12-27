using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GrpcClient.IssueBoard;
using Net10.Maui.Grpc.IssueBoard.Helpers;
using Net10.Maui.Grpc.IssueBoard.Models;

namespace Net10.Maui.Grpc.IssueBoard.ViewModels;

public class IssueListViewModel : INotifyPropertyChanged
{
    private readonly IssueServiceClient _client;
    private ObservableCollection<IssueListItem> _issues = new();
    private bool _isLoading;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<IssueListItem> Issues
    {
        get => _issues;
        set
        {
            _issues = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoadIssuesCommand { get; }
    public ICommand CreateIssueCommand { get; }
    public ICommand ViewIssueCommand { get; }
    public ICommand ExitCommand { get; }

    public IssueListViewModel(IssueServiceClient client)
    {
        _client = client;
        LoadIssuesCommand = new Command(async () => await LoadIssuesAsync());
        CreateIssueCommand = new Command(async () => await NavigateToCreateAsync());
        ViewIssueCommand = new Command<IssueListItem>(async (item) => await NavigateToDetailAsync(item));
        ExitCommand = new Command(ExitApplication);
    }

    public async Task InitializeAsync()
    {
        await LoadIssuesAsync();
    }

    private async Task LoadIssuesAsync()
    {
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        try
        {
            IsLoading = true;
            var issues = await _client.GetAllIssuesAsync(cts.Token);
            var items = issues.Select(i => new IssueListItem
            {
                Id = i.Id,
                AuthorName = i.AuthorName,
                CreatedAt = i.CreatedAt.ToDateTime(),
                Category = i.Category,
                Title = i.Title,
                StatusText = IssueStatusHelper.GetStatusText(i.Status),
                ResolverName = i.ResolverName,
                ResolvedAtText = i.ResolvedAt != null ? i.ResolvedAt.ToDateTime().ToString("yyyy/MM/dd HH:mm") : string.Empty
            }).ToList();

            Issues = new ObservableCollection<IssueListItem>(items);
        }
        catch (OperationCanceledException)
        {
            await Application.Current!.MainPage!.DisplayAlert("タイムアウト", "サーバーへの接続がタイムアウトしました。サーバーが起動しているか確認してください。", "OK");
        }
        catch (global::Grpc.Core.RpcException ex)
        {
            string message = ex.StatusCode switch
            {
                global::Grpc.Core.StatusCode.Unavailable => "サーバーに接続できません。ネットワーク接続とサーバーの起動状態を確認してください。",
                global::Grpc.Core.StatusCode.DeadlineExceeded => "サーバーからの応答がタイムアウトしました。",
                _ => $"通信エラーが発生しました: {ex.Status.Detail}"
            };
            await Application.Current!.MainPage!.DisplayAlert("通信エラー", message, "OK");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("エラー", $"課題の読み込みに失敗しました: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task NavigateToCreateAsync()
    {
        await Shell.Current.GoToAsync("create");
    }

    private async Task NavigateToDetailAsync(IssueListItem? item)
    {
        if (item != null)
        {
            await Shell.Current.GoToAsync($"detail?id={item.Id}");
        }
    }

    private void ExitApplication()
    {
#if ANDROID || WINDOWS
        Application.Current?.Quit();
#endif
        // iOS/macCatalystでは終了ボタン自体が非表示のため、このメソッドは呼ばれません
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
