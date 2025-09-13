using ExchangeHybridApi.Models;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Azure.Identity;
using System.Threading;
using System.Threading.Tasks;

namespace ExchangeHybridApi.Services;

public sealed class GraphMailboxService
{
    private readonly GraphOptions _opts;
    private readonly GraphServiceClient _graph;

    public GraphMailboxService(IOptions<GraphOptions> opts)
    {
        _opts = opts.Value;
        ClientSecretCredential credential = new ClientSecretCredential(_opts.TenantId, _opts.ClientId, _opts.ClientSecret);
        _graph = new GraphServiceClient(credential);
    }

    public async Task SetOofAsync(SetOofRequest req, CancellationToken ct)
    {
        DateTimeOffset start = req.StartUtc.HasValue ? req.StartUtc.Value : System.DateTimeOffset.UtcNow;
        DateTimeOffset end = req.EndUtc.HasValue ? req.EndUtc.Value : System.DateTimeOffset.UtcNow.AddDays(7);

        Microsoft.Graph.Models.MailboxSettings settings = new Microsoft.Graph.Models.MailboxSettings
        {
            AutomaticRepliesSetting = new Microsoft.Graph.Models.AutomaticRepliesSetting
            {
                Status = Microsoft.Graph.Models.AutomaticRepliesStatus.Scheduled,
                ExternalAudience = Microsoft.Graph.Models.ExternalAudienceScope.All,
                ScheduledStartDateTime = new Microsoft.Graph.Models.DateTimeTimeZone { DateTime = start.UtcDateTime.ToString("o"), TimeZone = "UTC" },
                ScheduledEndDateTime = new Microsoft.Graph.Models.DateTimeTimeZone { DateTime = end.UtcDateTime.ToString("o"), TimeZone = "UTC" },
                InternalReplyMessage = req.Message,
                ExternalReplyMessage = req.Message
            }
        };

        await _graph.Users[req.UserPrincipalName].MailboxSettings.PatchAsync(settings, cancellationToken: ct);
    }
}