using IQeSign.TicketBai.Models.Requests;
using IQeSign.TicketBai.Models.Responses;
using IQeSign.TicketBai.MultiTenant.Http;
using IQeSign.TicketBai.Services;

namespace IQeSign.TicketBai.MultiTenant.Services;

/// <summary>
/// Implementación de <see cref="ITicketBaiService"/> vinculada a un tenant concreto.
/// Todas las peticiones incluyen automáticamente el <c>credentialGuid</c> del tenant.
/// </summary>
internal sealed class TenantTicketBaiService : ITicketBaiService
{
    private readonly MultiTenantHttpClient _client;
    private readonly string _credentialGuid;

    internal TenantTicketBaiService(MultiTenantHttpClient client, string credentialGuid)
    {
        _client = client;
        _credentialGuid = credentialGuid;
    }

    /// <inheritdoc/>
    public Task<GetUsageResponse> GetUsageAsync(CancellationToken ct = default)
        => _client.GetAsync<GetUsageResponse>(_credentialGuid, "/api/v2/Ticketbai/Usage", ct);

    /// <inheritdoc/>
    public Task<AddDocumentResponse> AddDocumentAsync(AddDocumentRequest request, CancellationToken ct = default)
        => _client.PostAsync<AddDocumentResponse>(_credentialGuid, "/api/v2/TicketBai/Document", request, ct);

    /// <inheritdoc/>
    public Task<GetDocumentResponse> GetDocumentByIdAsync(string id, CancellationToken ct = default)
        => _client.GetAsync<GetDocumentResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}", ct);

    /// <inheritdoc/>
    public Task<DownloadDocumentResponse> DownloadDocumentAsync(string id, CancellationToken ct = default)
        => _client.GetAsync<DownloadDocumentResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}/Download", ct);

    /// <inheritdoc/>
    public Task<CancelDocumentResponse> CancelDocumentAsync(string id, CancellationToken ct = default)
        => _client.PutAsync<CancelDocumentResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}/Cancel", ct);

    /// <inheritdoc/>
    public Task<RetryDocumentResponse> RetryDocumentAsync(string id, CancellationToken ct = default)
        => _client.PutAsync<RetryDocumentResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}/Retry", ct);

    /// <inheritdoc/>
    public Task<ListDocumentsResponse> ListDocumentsAsync(GetDocumentListRequest? request = null, CancellationToken ct = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["initDate"] = request?.InitDate,
            ["finishDate"] = request?.FinishDate
        };

        return _client.GetAsync<ListDocumentsResponse>(_credentialGuid, "/api/v2/TicketBai/Document/List", queryParams, ct);
    }

    /// <inheritdoc/>
    public Task<AddDocumentResponse> AddZuzenduAsync(string id, AddDocumentRequest request, CancellationToken ct = default)
        => _client.PostAsync<AddDocumentResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}/Zuzendu", request, ct);

    /// <inheritdoc/>
    public Task<CancelZuzenduResponse> CancelZuzenduAsync(string id, CancellationToken ct = default)
        => _client.PutAsync<CancelZuzenduResponse>(_credentialGuid, $"/api/v2/TicketBai/Document/{Uri.EscapeDataString(id)}/Zuzendu/Cancel", ct);
}
