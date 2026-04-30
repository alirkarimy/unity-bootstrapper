using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class StartupRunner
{
    public event Action<int, int, string> OnStepStarted;         // (index1based, total, name)
    public event Action<string, int, int> OnStepRetry;           // (name, attempt, maxAttempts)
    public event Action<string, string, bool> OnStepFailed;      // (name, error, critical)
    public event Action OnAllCompleted;

    private readonly List<IStartupOperation> _ops;
    private readonly HashSet<int> _failedOpIndexes = new HashSet<int>();

    public StartupRunner(List<IStartupOperation> ops)
    {
        _ops = ops ?? throw new ArgumentNullException(nameof(ops));
    }

    public async Task<StartupRunResult> RunAsync(CancellationToken ct)
    {
        StartupLog.Info("Runner started.");
        var totalStopwatch = System.Diagnostics.Stopwatch.StartNew();

        _failedOpIndexes.Clear();
        var failures = new List<FailureInfo>();

        int total = _ops.Count;

        for (int i = 0; i < total; i++)
        {
            ct.ThrowIfCancellationRequested();

            var op = _ops[i];
            StartupLog.Info($"Starting step {i + 1}/{total}: {op.Name}");

            var sw = System.Diagnostics.Stopwatch.StartNew();
            OnStepStarted?.Invoke(i + 1, total, op.Name);

            var stepResult = await RunWithRetries(op, ct);

            sw.Stop();

            StartupLog.Info($"Finished step {op.Name} in {sw.ElapsedMilliseconds} ms | Success={stepResult.Success}");

            if (!stepResult.Success)
            {
                _failedOpIndexes.Add(i);
                failures.Add(new FailureInfo(op.Name, stepResult.Error, op.Critical));
                OnStepFailed?.Invoke(op.Name, stepResult.Error, op.Critical);

                StartupLog.Warn($"Step FAILED: {op.Name} | Critical={op.Critical} | Error={stepResult.Error}");

                if (op.Critical)
                {
                    // step فعلی failed شده
                    _failedOpIndexes.Add(i);

                    // ✅ همه stepهای بعدی که اصلاً ران نشدن
                    for (int j = i + 1; j < total; j++)
                        _failedOpIndexes.Add(j);

                    totalStopwatch.Stop();
                    StartupLog.Error($"Startup aborted after {totalStopwatch.ElapsedMilliseconds} ms");

                    return new StartupRunResult(false, failures);
                }
            }
        }

        totalStopwatch.Stop();
        StartupLog.Info($"All steps completed in {totalStopwatch.ElapsedMilliseconds} ms");

        OnAllCompleted?.Invoke();
        return failures.Count == 0
            ? StartupRunResult.Ok()
            : new StartupRunResult(false, failures);
    }


    public async Task<StartupRunResult> RetryFailedAsync(CancellationToken ct)
    {
        if (_failedOpIndexes.Count == 0)
            return StartupRunResult.Ok();

        var failures = new List<FailureInfo>();
        int total = _ops.Count;

        // Retry only failed ones, in original order
        for (int i = 0; i < total; i++)
        {
            if (!_failedOpIndexes.Contains(i)) continue;

            ct.ThrowIfCancellationRequested();

            var op = _ops[i];
            OnStepStarted?.Invoke(i + 1, total, op.Name);

            var stepResult = await RunWithRetries(op, ct);
            if (!stepResult.Success)
            {
                failures.Add(new FailureInfo(op.Name, stepResult.Error, op.Critical));
                OnStepFailed?.Invoke(op.Name, stepResult.Error, op.Critical);

                if (op.Critical)
                    return new StartupRunResult(false, failures);
            }
        }

        // Clear failed set if everything passed
        _failedOpIndexes.Clear();
        OnAllCompleted?.Invoke();
        return failures.Count == 0 ? StartupRunResult.Ok() : new StartupRunResult(false, failures);
    }
    private async Task<OpResult> RunWithRetries(IStartupOperation op, CancellationToken ct)
    {
        int maxAttempts = 1 + Mathf.Max(0, op.MaxRetries);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();

            if (attempt > 1)
            {
                StartupLog.Warn($"Retrying {op.Name} | Attempt {attempt}/{maxAttempts}");
                OnStepRetry?.Invoke(op.Name, attempt, maxAttempts);

                int backoffMs = (int)(500 * Math.Pow(2, attempt - 2));
                StartupLog.Info($"Backoff delay: {backoffMs} ms");
                await Task.Delay(backoffMs, ct);
            }

            try
            {
                StartupLog.Info($"Executing {op.Name} (Attempt {attempt})");

                var r = await op.RunAsync(ct);

                if (r.Success)
                {
                    StartupLog.Info($"{op.Name} succeeded on attempt {attempt}");
                    return r;
                }

                StartupLog.Warn($"{op.Name} returned failure: {r.Error}");

                if (attempt == maxAttempts)
                {
                    StartupLog.Error($"{op.Name} exhausted retries.");
                    return r;
                }
            }
            catch (OperationCanceledException)
            {
                StartupLog.Warn($"{op.Name} cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                StartupLog.Error($"{op.Name} threw exception: {ex}");

                if (attempt == maxAttempts)
                    return OpResult.Fail(ex.ToString());
            }
        }

        return OpResult.Fail("Unknown retry failure.");
    }

}

public interface IStartupOperation
{
    string Name { get; }
    bool Critical { get; }
    int MaxRetries { get; }      // total attempts = 1 + MaxRetries
    float Weight { get; } // default 1

    Task<OpResult> RunAsync(CancellationToken ct);
}

public readonly struct OpResult
{
    public bool Success { get; }
    public string Error { get; }

    private OpResult(bool success, string error)
    {
        Success = success;
        Error = error;
    }

    public static OpResult Ok() => new OpResult(true, "");
    public static OpResult Fail(string error) => new OpResult(false, error ?? "Unknown error");
}

public readonly struct FailureInfo
{
    public string Name { get; }
    public string Error { get; }
    public bool Critical { get; }

    public FailureInfo(string name, string error, bool critical)
    {
        Name = name;
        Error = error;
        Critical = critical;
    }
}

public readonly struct StartupRunResult
{
    public bool Success { get; }
    public List<FailureInfo> Failures { get; }

    public StartupRunResult(bool success, List<FailureInfo> failures)
    {
        Success = success;
        Failures = failures ?? new List<FailureInfo>();
    }

    public static StartupRunResult Ok() => new StartupRunResult(true, new List<FailureInfo>());
}

public static class StartupLog
{
    private const string PREFIX = "<color=#00C8FF>[STARTUP]</color>";

    public static void Info(string msg)
    {
        Debug.Log($"{PREFIX} {TimeStamp()} {msg}");
    }

    public static void Warn(string msg)
    {
        Debug.LogWarning($"{PREFIX} {TimeStamp()} {msg}");
    }

    public static void Error(string msg)
    {
        Debug.LogError($"{PREFIX} {TimeStamp()} {msg}");
    }

    private static string TimeStamp()
    {
        return $"[{Time.realtimeSinceStartup:0.000}s]";
    }
}
