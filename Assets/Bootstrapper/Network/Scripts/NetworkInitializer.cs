using Booali.Network.Api;
using Booali.Network.Config;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Booali.Network
{
    public enum NetworkInitializeStatus
    {
        NonInitialized,
        Initializing,
        Initialized
    }

    public class NetworkInitializer : MonoBehaviour
    {
        [SerializeField] private NetworkConfigSO configSO;

        private static NetworkInitializer instance;

        private static readonly List<Action<NetworkInitializeStatus>> initializedCallbacks =
            new List<Action<NetworkInitializeStatus>>();

        private static NetworkInitializeStatus initializationStatus = NetworkInitializeStatus.NonInitialized;

        // Async promise for initialization
        private static TaskCompletionSource<NetworkInitializeStatus> _initTcs;

        // Prevent stacking event subscriptions on retries
        private static bool _subscribedToApiEvents = false;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                // Optional: keep this alive if it's in a bootstrap scene
                // DontDestroyOnLoad(gameObject);
            }
            else
            {
                DestroyImmediate(gameObject);
            }
        }

        /// <summary>
        /// Legacy callback API (kept)
        /// </summary>
        public static void Initialize(Action<NetworkInitializeStatus> callback)
        {
            if (callback == null) return;

            lock (initializedCallbacks)
            {
                if (initializationStatus == NetworkInitializeStatus.Initialized)
                {
                    callback(initializationStatus);
                    return;
                }

                initializedCallbacks.Add(callback);

                // Ensure async init starts
                _ = InitializeAsyncInternal(CancellationToken.None);
            }
        }

        /// <summary>
        /// Awaitable API for startup runner
        /// </summary>
        public static Task<NetworkInitializeStatus> InitializeAsync(
            CancellationToken ct,
            int timeoutSeconds = 10)
        {
            return InitializeAsyncInternal(ct, timeoutSeconds);
        }

        /// <summary>
        /// Optional: allow retry from a clean state
        /// </summary>
        public static void ResetForRetry()
        {
            lock (initializedCallbacks)
            {
                initializationStatus = NetworkInitializeStatus.NonInitialized;

                // create a new promise next time
                _initTcs = null;

                // Unsubscribe if we were subscribed
                UnsubscribeApiEvents_NoLock();
            }
        }

        private static Task<NetworkInitializeStatus> InitializeAsyncInternal(
            CancellationToken ct,
            int timeoutSeconds = -1)
        {
            lock (initializedCallbacks)
            {
                if (instance == null)
                    throw new InvalidOperationException("NetworkInitializer instance is missing in the scene.");

                if (initializationStatus == NetworkInitializeStatus.Initialized)
                    return Task.FromResult(NetworkInitializeStatus.Initialized);

                // Create or reuse the current promise
                _initTcs ??= new TaskCompletionSource<NetworkInitializeStatus>(
                    TaskCreationOptions.RunContinuationsAsynchronously);

                // If already initializing, just return same task
                if (initializationStatus == NetworkInitializeStatus.Initializing)
                    return WithCancelAndTimeout(_initTcs.Task, ct, timeoutSeconds);

                // Start initialization
                initializationStatus = NetworkInitializeStatus.Initializing;

                SubscribeApiEvents_NoLock();

                // Kick your API init
                APIHandler.Initialize(
                    instance.configSO.BASE_URL,
                    "device-uuid",
                    instance.configSO.APP_VERSION,
                    instance);

                return WithCancelAndTimeout(_initTcs.Task, ct, timeoutSeconds);
            }
        }

        private static void SubscribeApiEvents_NoLock()
        {
            if (_subscribedToApiEvents) return;

            APIListener.WebCoreInitialized += WebcoreInitialized;
            APIListener.WebCoreInitializeFailed += WebcoreInitializeFailed;

            _subscribedToApiEvents = true;
        }

        private static void UnsubscribeApiEvents_NoLock()
        {
            if (!_subscribedToApiEvents) return;

            APIListener.WebCoreInitialized -= WebcoreInitialized;
            APIListener.WebCoreInitializeFailed -= WebcoreInitializeFailed;

            _subscribedToApiEvents = false;
        }

        private static void WebcoreInitializeFailed(string err)
        {
            lock (initializedCallbacks)
            {
                initializationStatus = NetworkInitializeStatus.NonInitialized;

                // Complete async promise
                _initTcs ??= new TaskCompletionSource<NetworkInitializeStatus>(
                    TaskCreationOptions.RunContinuationsAsynchronously);
                _initTcs.TrySetResult(initializationStatus);

                // Fire legacy callbacks
                CallInitializedCallbacks_NoLock();

                // Important: unsubscribe to avoid stacking on retry
                UnsubscribeApiEvents_NoLock();

                // Prepare for a clean retry next time
                _initTcs = null;
            }
        }

        private static void WebcoreInitialized()
        {
            lock (initializedCallbacks)
            {
                initializationStatus = NetworkInitializeStatus.Initialized;

                _initTcs ??= new TaskCompletionSource<NetworkInitializeStatus>(
                    TaskCreationOptions.RunContinuationsAsynchronously);
                _initTcs.TrySetResult(initializationStatus);

                CallInitializedCallbacks_NoLock();

                // Unsubscribe now that we're done
                UnsubscribeApiEvents_NoLock();
            }
        }

        private static void CallInitializedCallbacks_NoLock()
        {
            for (int i = 0; i < initializedCallbacks.Count; i++)
            {
                try
                {
                    initializedCallbacks[i]?.Invoke(initializationStatus);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
            initializedCallbacks.Clear();
        }

        private static async Task<NetworkInitializeStatus> WithCancelAndTimeout(
            Task<NetworkInitializeStatus> task,
            CancellationToken ct,
            int timeoutSeconds)
        {
            if (!ct.CanBeCanceled && timeoutSeconds <= 0)
                return await task;

            Task delayTask = null;
            if (timeoutSeconds > 0)
                delayTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds), CancellationToken.None);

            if (delayTask == null)
            {
                // cancellation only
                var completed = await Task.WhenAny(task, Task.Delay(Timeout.Infinite, ct));
                if (completed != task) throw new OperationCanceledException(ct);
                return await task;
            }
            else
            {
                // cancellation + timeout
                var cancelTask = ct.CanBeCanceled
                    ? Task.Delay(Timeout.Infinite, ct)
                    : Task.Delay(Timeout.InfiniteTimeSpan);

                var completed = await Task.WhenAny(task, delayTask, cancelTask);

                if (completed == task) return await task;
                if (completed == delayTask) return NetworkInitializeStatus.NonInitialized; // treat timeout as fail
                throw new OperationCanceledException(ct);
            }
        }
    }
}
