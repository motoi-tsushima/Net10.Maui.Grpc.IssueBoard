using Api.Grpc.IssueBoard.Models;
using Google.Protobuf.WellKnownTypes;

namespace Api.Grpc.IssueBoard.Mapping;

public static class IssueMapper
{
    public static IssueDto ToDto(Issue issue)
    {
        return new IssueDto
        {
            Id = issue.Id,
            AuthorName = issue.AuthorName,
            CreatedAt = Timestamp.FromDateTime(DateTime.SpecifyKind(issue.CreatedAt, DateTimeKind.Utc)),
            Category = issue.Category ?? string.Empty,
            Title = issue.Title,
            Description = issue.Description,
            Status = (IssueStatus)issue.Status,
            Resolution = issue.Resolution ?? string.Empty,
            ResolverName = issue.ResolverName ?? string.Empty,
            ResolvedAt = issue.ResolvedAt.HasValue 
                ? Timestamp.FromDateTime(DateTime.SpecifyKind(issue.ResolvedAt.Value, DateTimeKind.Utc))
                : null
        };
    }

    public static Issue ToModel(IssueDto dto)
    {
        return new Issue
        {
            Id = dto.Id,
            AuthorName = dto.AuthorName,
            CreatedAt = dto.CreatedAt.ToDateTime(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category,
            Title = dto.Title,
            Description = dto.Description,
            Status = (int)dto.Status,
            Resolution = string.IsNullOrWhiteSpace(dto.Resolution) ? null : dto.Resolution,
            ResolverName = string.IsNullOrWhiteSpace(dto.ResolverName) ? null : dto.ResolverName,
            ResolvedAt = dto.ResolvedAt?.ToDateTime()
        };
    }

    public static Issue CreateFromRequest(CreateIssueRequest request)
    {
        return new Issue
        {
            AuthorName = request.AuthorName,
            CreatedAt = DateTime.Now,
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category,
            Title = request.Title,
            Description = request.Description,
            Status = 0,
            Resolution = null,
            ResolverName = null,
            ResolvedAt = null
        };
    }

    public static void UpdateFromRequest(Issue issue, UpdateIssueRequest request)
    {
        issue.Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category;
        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.Status = (int)request.Status;
        issue.Resolution = string.IsNullOrWhiteSpace(request.Resolution) ? null : request.Resolution;
        issue.ResolverName = string.IsNullOrWhiteSpace(request.ResolverName) ? null : request.ResolverName;
        issue.ResolvedAt = DateTime.Now;
    }
}
