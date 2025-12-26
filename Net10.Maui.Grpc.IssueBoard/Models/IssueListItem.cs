namespace Net10.Maui.Grpc.IssueBoard.Models;

public class IssueListItem
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string ResolverName { get; set; } = string.Empty;
    public string ResolvedAtText { get; set; } = string.Empty;
}
