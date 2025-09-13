namespace ExchangeHybridApi.Models;

public sealed record SetOofRequest(
    string UserPrincipalName,
    string Message,
    DateTimeOffset? StartUtc,
    DateTimeOffset? EndUtc
);

public sealed record RemoteMailboxBaselineRequest(
    string Identity,
    string PrimarySmtpAddress,
    string RemoteRoutingAddress,
    bool EnableEmailAddressPolicy,
    string? RetentionPolicy
);

public sealed class GraphOptions
{
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string[] Scopes { get; set; } = System.Array.Empty<string>();
}

public sealed class RunbookOptions
{
    public string PwshPath { get; set; } = "powershell.exe";
    public string ExecutionPolicy { get; set; } = "Bypass";
    public string ScriptPath_EnableRemoteMailbox { get; set; } = string.Empty;
    public string Proxy { get; set; } = string.Empty;
    public string SqlConnectionString { get; set; } = string.Empty;
}