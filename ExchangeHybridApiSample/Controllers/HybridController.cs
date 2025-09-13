using ExchangeHybridApi.Models;
using ExchangeHybridApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace ExchangeHybridApi.Controllers;

[ApiController]
[Route("api/hybrid")]
public sealed class HybridController : ControllerBase
{
    private readonly GraphMailboxService _graph;
    private readonly IRunbookQueue _queue;
    private readonly RunbookOptions _runbookOpts;

    public HybridController(GraphMailboxService graph, IRunbookQueue queue, IOptions<RunbookOptions> runbookOpts)
    {
        _graph = graph;
        _queue = queue;
        _runbookOpts = runbookOpts.Value;
    }

    [HttpPost("oof")]
    public async Task<IActionResult> SetOof([FromBody] SetOofRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.UserPrincipalName) || string.IsNullOrWhiteSpace(req.Message))
        {
            return BadRequest("UserPrincipalName and Message are required.");
        }

        await _graph.SetOofAsync(req, ct);
        return Ok(new { status = "ok", user = req.UserPrincipalName });
    }

    [HttpPost("remote-mailbox/baseline")]
    public IActionResult RemoteMailboxBaseline([FromBody] RemoteMailboxBaselineRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Identity) ||
            string.IsNullOrWhiteSpace(req.PrimarySmtpAddress) ||
            string.IsNullOrWhiteSpace(req.RemoteRoutingAddress))
        {
            return BadRequest("Identity, PrimarySmtpAddress, and RemoteRoutingAddress are required.");
        }

        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "Identity", req.Identity },
            { "PrimarySmtpAddress", req.PrimarySmtpAddress },
            { "RemoteRoutingAddress", req.RemoteRoutingAddress }
        };

        if (req.EnableEmailAddressPolicy)
        {
            parameters["EnableEmailAddressPolicy"] = "$true";
        }

        if (!string.IsNullOrWhiteSpace(req.RetentionPolicy))
        {
            parameters["RetentionPolicy"] = req.RetentionPolicy!;
        }

        _queue.Enqueue(_runbookOpts.ScriptPath_EnableRemoteMailbox, parameters);
        return Accepted(new { status = "queued", job = "EnableRemoteMailbox" });
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timeUtc = System.DateTime.UtcNow });
    }
}