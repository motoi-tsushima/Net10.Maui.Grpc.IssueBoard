using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GrpcClient.IssueBoard;

namespace Net10.Maui.Grpc.IssueBoard.ViewModels;

public class IssueCreateViewModel : INotifyPropertyChanged
{
    private readonly IssueServiceClient _client;
    private bool _isLoading;
    private string _authorName = string.Empty;
    private string _category = string.Empty;
    private string _title = string.Empty;
    private string _description = string.Empty;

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

    public ICommand CreateCommand { get; }
    public ICommand BackCommand { get; }

    public IssueCreateViewModel(IssueServiceClient client)
    {
        _client = client;
        CreateCommand = new Command(async () => await CreateIssueAsync(), () => !IsLoading);
        BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        
        LoadSavedAuthorName();
    }

    private void LoadSavedAuthorName()
    {
        if (Preferences.ContainsKey("AuthorName"))
        {
            AuthorName = Preferences.Get("AuthorName", string.Empty);
        }
    }

    private async Task CreateIssueAsync()
    {
        if (string.IsNullOrWhiteSpace(AuthorName))
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "記入者氏名を入力してください", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題タイトルを入力してください", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題の文面を入力してください", "OK");
            return;
        }

        if (AuthorName.Length > 50)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "記入者氏名は50文字以内で入力してください", "OK");
            return;
        }

        if (Title.Length > 100)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題タイトルは100文字以内で入力してください", "OK");
            return;
        }

        if (Description.Length > 2000)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "課題の文面は2000文字以内で入力してください", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(Category) && Category.Length > 30)
        {
            await Application.Current!.MainPage!.DisplayAlert("入力エラー", "カテゴリ名は30文字以内で入力してください", "OK");
            return;
        }

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        
        try
        {
            IsLoading = true;
            ((Command)CreateCommand).ChangeCanExecute();
            
            await _client.CreateIssueAsync(AuthorName, Category, Title, Description, cts.Token);
            
            Preferences.Set("AuthorName", AuthorName);
            
            await Application.Current!.MainPage!.DisplayAlert("成功", "課題を登録しました", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (OperationCanceledException)
        {
            await Application.Current!.MainPage!.DisplayAlert("タイムアウト", "サーバーへの接続がタイムアウトしました", "OK");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("エラー", $"課題の登録に失敗しました: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
            ((Command)CreateCommand).ChangeCanExecute();
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
