using Grpc.Core;
using Grpc.Net.Client;
using System.Net.Http;

namespace GrpcClient.IssueBoard;

public class IssueServiceClient : IDisposable
{
    private readonly GrpcChannel _channel;
    private readonly IssueService.IssueServiceClient _client;
    private readonly HttpMessageHandler? _httpHandler;

    public IssueServiceClient(string serverAddress)
    {
        // For HTTP (not HTTPS), we need to configure the handler to allow HTTP/2
        if (serverAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        {
            _httpHandler = new SocketsHttpHandler
            {
                EnableMultipleHttp2Connections = true,
                // Set connection timeout for Android emulator
                ConnectTimeout = TimeSpan.FromSeconds(10),
                // Keep connections alive
                KeepAlivePingDelay = TimeSpan.FromSeconds(60),
                KeepAlivePingTimeout = TimeSpan.FromSeconds(30)
            };

            _channel = GrpcChannel.ForAddress(serverAddress, new GrpcChannelOptions
            {
                HttpHandler = _httpHandler,
                // Add retry policy for flaky connections
                MaxRetryAttempts = 3,
                MaxRetryBufferSize = 16 * 1024 * 1024,
                MaxRetryBufferPerCallSize = 1024 * 1024
            });
        }
        else
        {
            // For HTTPS, use default settings
            _channel = GrpcChannel.ForAddress(serverAddress);
        }

        _client = new IssueService.IssueServiceClient(_channel);
    }

    public async Task<IssueDto[]> GetAllIssuesAsync(CancellationToken cancellationToken = default)
    {
        var request = new GetAllIssuesRequest();
        var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(10), cancellationToken: cancellationToken);
        var response = await _client.GetAllIssuesAsync(request, options);
        return response.Issues.ToArray();
    }

    public async Task<IssueDto> GetIssueByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var request = new GetIssueByIdRequest { Id = id };
        var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(10), cancellationToken: cancellationToken);
        return await _client.GetIssueByIdAsync(request, options);
    }

    public async Task<IssueDto> CreateIssueAsync(string authorName, string category, string title, string description, CancellationToken cancellationToken = default)
    {
        var request = new CreateIssueRequest
        {
            AuthorName = authorName,
            Category = category ?? string.Empty,
            Title = title,
            Description = description
        };
        var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(15), cancellationToken: cancellationToken);
        return await _client.CreateIssueAsync(request, options);
    }

    public async Task<IssueDto> UpdateIssueAsync(int id, string category, string title, string description,
        IssueStatus status, string resolution, string resolverName, CancellationToken cancellationToken = default)
    {
        var request = new UpdateIssueRequest
        {
            Id = id,
            Category = category ?? string.Empty,
            Title = title,
            Description = description,
            Status = status,
            Resolution = resolution ?? string.Empty,
            ResolverName = resolverName ?? string.Empty
        };
        var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(15), cancellationToken: cancellationToken);
        return await _client.UpdateIssueAsync(request, options);
    }

    public async Task<bool> DeleteIssueAsync(int id, CancellationToken cancellationToken = default)
    {
        var request = new DeleteIssueRequest { Id = id };
        var options = new CallOptions(deadline: DateTime.UtcNow.AddSeconds(10), cancellationToken: cancellationToken);
        var response = await _client.DeleteIssueAsync(request, options);
        return response.Success;
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _httpHandler?.Dispose();
    }
}
