using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueGrpcService : IssueService.IssueServiceBase
{
    private readonly ILogger<IssueGrpcService> _logger;
    private readonly IssuesDbContext _dbContext;

    public IssueGrpcService(ILogger<IssueGrpcService> logger, IssuesDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public override async Task<GetAllIssuesResponse> GetAllIssues(
        GetAllIssuesRequest request, 
        ServerCallContext context)
    {
        var issues = await _dbContext.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var response = new GetAllIssuesResponse();
        response.Issues.AddRange(issues.Select(IssueMapper.ToDto));

        return response;
    }

    public override async Task<IssueDto> GetIssueById(
        GetIssueByIdRequest request, 
        ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);

        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        return IssueMapper.ToDto(issue);
    }

    public override async Task<IssueDto> CreateIssue(
        CreateIssueRequest request, 
        ServerCallContext context)
    {
        var issue = IssueMapper.CreateFromRequest(request);

        _dbContext.Issues.Add(issue);
        await _dbContext.SaveChangesAsync();

        return IssueMapper.ToDto(issue);
    }

    public override async Task<IssueDto> UpdateIssue(
        UpdateIssueRequest request, 
        ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);

        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        IssueMapper.UpdateFromRequest(issue, request);
        await _dbContext.SaveChangesAsync();

        return IssueMapper.ToDto(issue);
    }

    public override async Task<DeleteIssueResponse> DeleteIssue(
        DeleteIssueRequest request, 
        ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);

        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        _dbContext.Issues.Remove(issue);
        await _dbContext.SaveChangesAsync();

        return new DeleteIssueResponse { Success = true };
    }
}
