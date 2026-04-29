using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Alec.App.AppBootstrap
{
    /// <summary>
    /// Real bootstrapper that runs StartupRunner operations and updates SplashDialog.
    /// Used by Navigation via RunBootstrapAction.
    /// </summary>
    public sealed class AppBootstrapper : IBootstrapper
    {
        public bool IsDone { get; private set; }

        private readonly IAppState _appState;
        private readonly List<IStartupOperation> _ops;
        private StartupRunner _runner;
        private BootstrapViewController bootsrapView;
        private TaskCompletionSource<bool> _untilSuccess =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task UntilSuccess => _untilSuccess.Task;

        private void MarkSuccess()
        {
            if (!_untilSuccess.Task.IsCompleted)
                _untilSuccess.TrySetResult(true);
        }

        // اگر می‌خوای بعداً دوباره bootstrap بشه:
        private void ResetUntilSuccess()
        {
            if (_untilSuccess.Task.IsCompleted)
                _untilSuccess = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }
        public AppBootstrapper(IAppState appState, List<IStartupOperation> ops, BootstrapViewController viewController)
        {
            _appState = appState;
            _ops = ops ?? throw new ArgumentNullException(nameof(ops));
            bootsrapView = viewController;
            bootsrapView.SetRetryButtonOnClick((() => { RetryFailedAsync(new CancellationToken()); }));

        }


        private void EnsureRunnerWired()
        {
            if (_runner != null) return;

            _runner = new StartupRunner(_ops);

            // Hook UI callbacks exactly like your current code
            _runner.OnStepStarted += async (index, total, name) =>
            {
                bootsrapView?.SetStatus($"[{index}/{total}] {name}");
                bootsrapView?.SetProgress(index - 1, total);
            };

            _runner.OnStepRetry += async (name, attempt, max) =>
            {
                bootsrapView?.SetStatus($"{name} (retry {attempt}/{max})");
            };

            _runner.OnStepFailed += (name, error, critical) =>
            {
                Debug.LogWarning($"Startup step failed: {name} | critical={critical}\n{error}");
            };

            _runner.OnAllCompleted += async () =>
            {
                bootsrapView?.SetProgress(_ops.Count, _ops.Count);
                bootsrapView?.SetStatus("Startup complete.");
            };
        }

        public async Task RunAsync(CancellationToken ct)
        {
            if (IsDone || (_appState != null && _appState.IsNetworkInitialized))
            {
                IsDone = true;
                return;
            }

            EnsureRunnerWired();

            bootsrapView?.ShowLoadingUI(true);
            bootsrapView?.ShowErrorUI(false);
            bootsrapView?.SetStatus("Starting...");
            bootsrapView?.SetError("");

            StartupLog.Info("Runner started via AppBootstrapper.");

            var result = await _runner.RunAsync(ct);

            StartupLog.Info($"Startup finished. Success={result.Success}");

            if (result.Success)
            {
                IsDone = true;

                // ✅ This is the key: gate will stop injecting after this
                // (Depending on your AppState implementation, adjust this line)
                if (_appState is App.AppBootstrap.AppState concrete)
                    concrete.IsNetworkInitialized = true;
                // اگر AppState تو setter نداره، همینجا یک متد مثل MarkInitialized() صدا بزن.
                MarkSuccess();
                return;
            }

            // Failed: show error UI (same as your current)
            bootsrapView?.ShowLoadingUI(false);
            bootsrapView?.ShowErrorUI(true);
            bootsrapView?.SetError(BootstrapView.BuildFailureMessage(result));
            bootsrapView?.SetStatus("Startup failed.");

        }

        public async Task RetryFailedAsync(CancellationToken ct)
        {
            EnsureRunnerWired();

            bootsrapView?.ShowErrorUI(false);
            bootsrapView?.ShowLoadingUI(true);
            bootsrapView?.SetStatus("Retrying failed steps...");

            var result = await _runner.RetryFailedAsync(ct);

            if (result.Success)
            {
                IsDone = true;
                if (_appState is App.AppBootstrap.AppState concrete)
                    concrete.IsNetworkInitialized = true;

                MarkSuccess();

                return;
            }

            bootsrapView?.ShowLoadingUI(false);
            bootsrapView?.ShowErrorUI(true);
            bootsrapView?.SetError(BootstrapView.BuildFailureMessage(result));
            bootsrapView?.SetStatus("Still failing.");
        }

        public async Task RetryAllAsync(CancellationToken ct)
        {
            EnsureRunnerWired();

            bootsrapView?.ShowErrorUI(false);
            bootsrapView?.ShowLoadingUI(true);
            bootsrapView?.SetStatus("Retrying all steps...");

            var result = await _runner.RunAsync(ct);

            if (result.Success)
            {
                IsDone = true;
                if (_appState is App.AppBootstrap.AppState concrete)
                    concrete.IsNetworkInitialized = true;

                MarkSuccess();

                return;
            }

            bootsrapView?.ShowLoadingUI(false);
            bootsrapView?.ShowErrorUI(true);
            bootsrapView?.SetError(BootstrapView.BuildFailureMessage(result));
            bootsrapView?.SetStatus("Still failing.");
        }
    }
}