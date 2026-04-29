
using System.Threading;
using System.Threading.Tasks;

public interface IBootstrapper
{
    bool IsDone { get; }
    Task RunAsync(CancellationToken ct);
    Task RetryFailedAsync(CancellationToken ct);
    Task RetryAllAsync(CancellationToken ct);
    Task UntilSuccess { get; }

}