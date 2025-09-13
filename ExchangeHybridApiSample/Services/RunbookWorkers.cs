using ExchangeHybridApi.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ExchangeHybridApi.Services;

public sealed class RunbookWorker : BackgroundService
{
    private readonly ILogger<RunbookWorker> _log;
    private readonly IRunbookQueue _queue;
    private readonly RunbookOptions _opts;

    public RunbookWorker(ILogger<RunbookWorker> log, IRunbookQueue queue, IOptions<RunbookOptions> opts)
    {
        _log = log;
        _queue = queue;
        _opts = opts.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            (string ScriptPath, IDictionary<string, string> Parameters) job;
            if (_queue.TryDequeue(out job))
            {
                try
                {
                    await RunScriptAsync(job.ScriptPath, job.Parameters, stoppingToken);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Runbook failed: {Script}", job.ScriptPath);
                }
            }
            else
            {
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    private async Task RunScriptAsync(string scriptPath, IDictionary<string, string> parameters, CancellationToken ct)
    {
        List<string> argList = new List<string>
        {
            "-ExecutionPolicy", _opts.ExecutionPolicy,
            "-NoProfile",
            "-NonInteractive",
            "-File", $"\"{scriptPath}\""
        };

        foreach (KeyValuePair<string, string> kv in parameters)
        {
            string safeValue = kv.Value.Replace("\"", "\\\"");
            argList.Add($"-{kv.Key} \"{safeValue}\"");
        }

        if (!string.IsNullOrWhiteSpace(_opts.Proxy))
        {
            string safeProxy = _opts.Proxy.Replace("\"", "\\\"");
            argList.Add($"-ProxyUri \"{safeProxy}\"");
        }

        if (!string.IsNullOrWhiteSpace(_opts.SqlConnectionString))
        {
            string safeConn = _opts.SqlConnectionString.Replace("\"", "\\\"");
            argList.Add($"-SqlConnectionString \"{safeConn}\"");
        }

        StringBuilder argsBuilder = new StringBuilder();
        for (int i = 0; i < argList.Count; i++)
        {
            if (i > 0) { argsBuilder.Append(' '); }
            argsBuilder.Append(argList[i]);
        }
        string args = argsBuilder.ToString();

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = _opts.PwshPath,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process proc = new Process();
        proc.StartInfo = psi;

        try
        {
            proc.Start();

            string stdout = await proc.StandardOutput.ReadToEndAsync();
            string stderr = await proc.StandardError.ReadToEndAsync();

            Task waitTask = proc.WaitForExitAsync(ct);
            await waitTask;

            if (proc.ExitCode != 0)
            {
                throw new InvalidOperationException($"Runbook exit code {proc.ExitCode}. STDERR: {stderr}");
            }

            if (!string.IsNullOrWhiteSpace(stdout))
            {
                _log.LogInformation("Runbook output: {Out}", stdout);
            }
        }
        finally
        {
            proc.Dispose();
        }
    }
}