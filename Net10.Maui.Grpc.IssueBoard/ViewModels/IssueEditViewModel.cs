using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GrpcClient.IssueBoard;
using Net10.Maui.Grpc.IssueBoard.Helpers;

namespace Net10.Maui.Grpc.IssueBoard.ViewModels;

public class IssueEditViewModel : INotifyPropertyChanged, IQueryAttributable
{
    private readonly IssueServiceClient _client;
    private IssueDto? _originalIssue;
    private bool _isLoading;

    private string _authorName = string.Empty;
    private string _createdAt = string.Empty;
    private string _category = string.Empty;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private StatusOption? _selectedStatus;
    private string _resolution = string.Empty;
    private string _resolverName = string.Empty;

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

    public string AuthorName
    {
        get => _authorName;
        set
        {
            _authorName = value;
            OnPropertyChanged();
        }
    }

    public string CreatedAt
    {
        get => _createdAt;
        set
        {
            _createdAt = value;
            OnPropertyChanged();
        }
    }

    public string Category
    {
        get => _category;
        set
        {
            _category = value;
            OnPropertyChanged();
        }
    }

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnPropertyChanged();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged();
        }
    }

    public StatusOption? SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            _selectedStatus = value;
            OnPropertyChanged();
        }
    }

    public string Resolution
    {
        get => _resolution;
        set
        {
            _resolution = value;
            OnPropertyChanged();
        }
    }

    public string ResolverName
    {
        get => _resolverName;
        set
        {
            _resolverName = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<StatusOption> Statuses { get; }

    public ICommand UpdateCommand { get; }
    public ICommand BackCommand { get; }

    public IssueEditViewModel(IssueServiceClient client)
    {
        _client = client;
        Statuses = new ObservableCollection<StatusOption>(IssueStatusHelper.GetAllStatuses());
        UpdateCommand = new Command(async () => await UpdateIssueAsync());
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
            _originalIssue = await _client.GetIssueByIdAsync(id, cts.Token);
            
            AuthorName = _originalIssue.AuthorName;
            CreatedAt = _originalIssue.CreatedAt.ToDateTime().ToString("yyyy/MM/dd HH:mm:ss");
            Category = _originalIssue.Category;
            Title = _originalIssue.Title;
            Description = _originalIssue.Description;
            SelectedStatus = Statuses.FirstOrDefault(s => s.Status == _originalIssue.Status);
            Resolution = _originalIssue.Resolution;
            ResolverName = _originalIssue.ResolverName;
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

    private async Task UpdateIssueAsync()
    {
        if (_originalIssue == null)
            return;

        if (string.IsNullOrWhiteSpace(Title))
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題タイトルを入力してください", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題の詳細を入力してください", "OK");
            return;
        }

        if (Title.Length > 100)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題タイトルは100文字以内で入力してください", "OK");
            return;
        }

        if (Description.Length > 2000)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題の詳細は2000文字以内で入力してください", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(Category) && Category.Length > 30)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "カテゴリは30文字以内で入力してください", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(Resolution) && Resolution.Length > 2000)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "解決の詳細は2000文字以内で入力してください", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(ResolverName) && ResolverName.Length > 50)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "解決責任者名は50文字以内で入力してください", "OK");
            return;
        }

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        try
        {
            IsLoading = true;
            await _client.UpdateIssueAsync(
                _originalIssue.Id,
                Category,
                Title,
                Description,
                SelectedStatus?.Status ?? IssueStatus.NotStarted,
                Resolution,
                ResolverName,
                cts.Token);

            await Application.Current!.MainPage!.DisplayAlert("成功", "課題を更新しました", "OK");
            await Shell.Current.GoToAsync("..");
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
                global::Grpc.Core.StatusCode.InvalidArgument => $"入力データが無効です: {ex.Status.Detail}",
                _ => $"通信エラーが発生しました: {ex.Status.Detail}"
            };
            await Application.Current!.MainPage!.DisplayAlert("通信エラー", message, "OK");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("エラー", $"課題の更新に失敗しました: {ex.Message}", "OK");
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
