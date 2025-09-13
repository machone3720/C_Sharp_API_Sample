using System.Collections.Generic;

namespace ExchangeHybridApi.Services;

public sealed class InMemoryRunbookQueue : IRunbookQueue
{
    private readonly Queue<(string ScriptPath, IDictionary<string, string> Parameters)> _queue;

    public InMemoryRunbookQueue()
    {
        _queue = new Queue<(string ScriptPath, IDictionary<string, string> Parameters)>();
    }

    public void Enqueue(string scriptPath, IDictionary<string, string> parameters)
    {
        _queue.Enqueue((scriptPath, parameters));
    }

    public bool TryDequeue(out (string ScriptPath, IDictionary<string, string> Parameters) job)
    {
        if (_queue.Count > 0)
        {
            job = _queue.Dequeue();
            return true;
        }
        job = default;
        return false;
    }
}