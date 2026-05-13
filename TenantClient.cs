using IQeSign.TicketBai.MultiTenant.Http;
using IQeSign.TicketBai.MultiTenant.Services;
using IQeSign.TicketBai.Services;

namespace IQeSign.TicketBai.MultiTenant;

/// <summary>
/// Representa el contexto de un tenant concreto dentro de la plataforma IQ eSign TicketBAI.
/// Expone los servicios <see cref="Certificate"/>, <see cref="TicketBai"/> y <see cref="Received"/>
/// ya vinculados al <c>credentialGuid</c> del tenant, de forma que las llamadas no requieren
/// volver a indicar las credenciales.
/// </summary>
/// <example>
/// <code>
/// var tenant = multiTenantClient.ForTenant("credentialGuid-del-cliente");
/// var response = await tenant.TicketBai.AddDocumentAsync(request, ct);
/// var certs = await tenant.Certificate.ListAsync(ct);
/// </code>
/// </example>
public sealed class TenantClient
{
    /// <summary>
    /// Servicio de gestión de certificados digitales (.pfx) para este tenant.
    /// </summary>
    public ICertificateService Certificate { get; }

    /// <summary>
    /// Servicio de gestión de documentos TicketBAI emitidos para este tenant.
    /// </summary>
    public ITicketBaiService TicketBai { get; }

    /// <summary>
    /// Servicio de gestión de facturas recibidas TicketBAI para este tenant.
    /// </summary>
    public ITicketBaiReceivedService Received { get; }

    internal TenantClient(MultiTenantHttpClient httpClient, string credentialGuid)
    {
        Certificate = new TenantCertificateService(httpClient, credentialGuid);
        TicketBai = new TenantTicketBaiService(httpClient, credentialGuid);
        Received = new TenantTicketBaiReceivedService(httpClient, credentialGuid);
    }
}
