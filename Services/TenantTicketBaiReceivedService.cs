using IQeSign.TicketBai.Models.Requests;
using IQeSign.TicketBai.Models.Responses;
using IQeSign.TicketBai.MultiTenant.Http;
using IQeSign.TicketBai.Services;

namespace IQeSign.TicketBai.MultiTenant.Services;

/// <summary>
/// Implementación de <see cref="ITicketBaiReceivedService"/> vinculada a un tenant concreto.
/// Todas las peticiones incluyen automáticamente el <c>credentialGuid</c> del tenant.
/// </summary>
internal sealed class TenantTicketBaiReceivedService : ITicketBaiReceivedService
{
    private readonly MultiTenantHttpClient _client;
    private readonly string _credentialGuid;

    internal TenantTicketBaiReceivedService(MultiTenantHttpClient client, string credentialGuid)
    {
        _client = client;
        _credentialGuid = credentialGuid;
    }

    /// <inheritdoc/>
    public Task<AddReceivedResponse> AddReceivedAsync(AddReceivedRequest request, CancellationToken ct = default)
        => _client.PostAsync<AddReceivedResponse>(_credentialGuid, "/api/v2/TicketBai/Received", request, ct);

    /// <inheritdoc/>
    public Task<CancelReceivedResponse> CancelReceivedAsync(string id, CancelReceivedRequest request, CancellationToken ct = default)
        => _client.PutAsync<CancelReceivedResponse>(_credentialGuid, $"/api/v2/TicketBai/Received/{Uri.EscapeDataString(id)}/Cancel", request, ct);

    /// <inheritdoc/>
    public Task<CheckReceivedResponse> CheckReceivedAsync(string id, CheckReceivedRequest request, CancellationToken ct = default)
        => _client.PutAsync<CheckReceivedResponse>(_credentialGuid, $"/api/v2/TicketBai/Received/{Uri.EscapeDataString(id)}/Check", request, ct);

    /// <inheritdoc/>
    public Task<UpdateReceivedResponse> UpdateReceivedAsync(string id, UpdateReceivedRequest request, CancellationToken ct = default)
        => _client.PutAsync<UpdateReceivedResponse>(_credentialGuid, $"/api/v2/TicketBai/Received/{Uri.EscapeDataString(id)}", request, ct);

    /// <inheritdoc/>
    public Task<ListReceivedResponse> ListReceivedAsync(GetDocumentListRequest? request = null, CancellationToken ct = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["initDate"] = request?.InitDate,
            ["finishDate"] = request?.FinishDate
        };

        return _client.GetAsync<ListReceivedResponse>(_credentialGuid, "/api/v2/TicketBai/Received/List", queryParams, ct);
    }
}
