using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GrpcClient.IssueBoard;
using Net10.Maui.Grpc.IssueBoard.Helpers;

namespace Net10.Maui.Grpc.IssueBoard.ViewModels;

public class IssueDeleteViewModel : INotifyPropertyChanged, IQueryAttributable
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

    public ICommand DeleteCommand { get; }
    public ICommand BackCommand { get; }

    public IssueDeleteViewModel(IssueServiceClient client)
    {
        _client = client;
        DeleteCommand = new Command(async () => await DeleteIssueAsync());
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
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        try
        {
            IsLoading = true;
            _issue = await _client.GetIssueByIdAsync(id, cts.Token);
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
        catch (OperationCanceledException)
        {
            await Application.Current!.MainPage!.DisplayAlert("タイムアウト", "サーバーへの接続がタイムアウトしました。サーバーが起動しているか確認してください。", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (global::Grpc.Core.RpcException ex)
        {
            string message = ex.StatusCode switch
            {
                global::Grpc.Core.StatusCode.Unavailable => "サーバーに接続できません。ネットワーク接続とサーバーの起動状態を確認してください。",
                global::Grpc.Core.StatusCode.DeadlineExceeded => "サーバーからの応答がタイムアウトしました。",
                global::Grpc.Core.StatusCode.NotFound => "指定された課題が見つかりませんでした。",
                _ => $"通信エラーが発生しました: {ex.Status.Detail}"
            };
            await Application.Current!.MainPage!.DisplayAlert("通信エラー", message, "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("エラー", $"課題の読み込みに失敗しました: {ex.Message}", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task DeleteIssueAsync()
    {
        if (_issue == null)
            return;

        bool confirm = await Application.Current!.MainPage!.DisplayAlert(
            "確認",
            "この課題を削除してもよろしいですか?",
            "削除",
            "キャンセル");

        if (!confirm)
            return;

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        try
        {
            IsLoading = true;
            await _client.DeleteIssueAsync(_issue.Id, cts.Token);
            await Application.Current!.MainPage!.DisplayAlert("成功", "課題を削除しました", "OK");
            await Shell.Current.GoToAsync("../..");
        }
        catch (OperationCanceledException)
        {
            await Application.Current!.MainPage!.DisplayAlert("タイムアウト", "サーバーへの接続がタイムアウトしました。ネットワーク接続とサーバーの起動状態を確認してください。", "OK");
        }
        catch (global::Grpc.Core.RpcException ex)
        {
            string message = ex.StatusCode switch
            {
                global::Grpc.Core.StatusCode.Unavailable => "サーバーに接続できません。ネットワーク接続とサーバーの起動状態を確認してください。",
                global::Grpc.Core.StatusCode.DeadlineExceeded => "サーバーからの応答がタイムアウトしました。",
                global::Grpc.Core.StatusCode.NotFound => "指定された課題が見つかりませんでした。",
                _ => $"通信エラーが発生しました: {ex.Status.Detail}"
            };
            await Application.Current!.MainPage!.DisplayAlert("通信エラー", message, "OK");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("エラー", $"課題の削除に失敗しました: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
