using System.Collections.Generic;

namespace ExchangeHybridApi.Services;

public interface IRunbookQueue
{
    void Enqueue(string scriptPath, IDictionary<string, string> parameters);
    bool TryDequeue(out (string ScriptPath, IDictionary<string, string> Parameters) job);
}