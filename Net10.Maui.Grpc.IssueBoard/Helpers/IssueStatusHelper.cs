using GrpcClient.IssueBoard;

namespace Net10.Maui.Grpc.IssueBoard.Helpers;

public static class IssueStatusHelper
{
    public static string GetStatusText(IssueStatus status)
    {
        return status switch
        {
            IssueStatus.NotStarted => "未着手",
            IssueStatus.InProgress => "着手中",
            IssueStatus.ResolutionFailed => "解決失敗",
            IssueStatus.CannotVerify => "課題確認不能",
            IssueStatus.Resolved => "解決済み",
            _ => "不明"
        };
    }

    public static List<StatusOption> GetAllStatuses()
    {
        return new List<StatusOption>
        {
            new StatusOption { Status = IssueStatus.NotStarted, Text = "未着手" },
            new StatusOption { Status = IssueStatus.InProgress, Text = "着手中" },
            new StatusOption { Status = IssueStatus.ResolutionFailed, Text = "解決失敗" },
            new StatusOption { Status = IssueStatus.CannotVerify, Text = "課題確認不能" },
            new StatusOption { Status = IssueStatus.Resolved, Text = "解決済み" }
        };
    }
}

public class StatusOption
{
    public IssueStatus Status { get; set; }
    public string Text { get; set; } = string.Empty;
}
