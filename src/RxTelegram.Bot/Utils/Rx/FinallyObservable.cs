using System;
using System.Threading;

namespace RxTelegram.Bot.Utils.Rx;

internal class FinallyObservable<T>(IObservable<T> source, Action onTerminate) : IObservable<T>
{
    private readonly IObservable<T> _source = source ?? throw new ArgumentNullException(nameof(source));
    private readonly Action _onTerminate = onTerminate ?? throw new ArgumentNullException(nameof(onTerminate));

    public IDisposable Subscribe(IObserver<T> observer)
    {
        if (observer == null)
        {
            throw new ArgumentNullException(nameof(observer));
        }

        var finallyObserver = new FinallyObserver(observer, _onTerminate);
        finallyObserver.Attach(_source.Subscribe(finallyObserver));

        return new DisposableAction(finallyObserver.DisposeSubscription);
    }

    private sealed class FinallyObserver(IObserver<T> observer, Action onTerminate) : IObserver<T>
    {
        private int _terminated;
        private IDisposable _subscription;

        public void Attach(IDisposable subscription)
        {
            _subscription = subscription;

            // the source may have terminated while subscribing
            if (Volatile.Read(ref _terminated) == 1)
            {
                DisposeSubscription();
            }
        }

        public void DisposeSubscription()
        {
            Interlocked.Exchange(ref _subscription, null)?.Dispose();
            Terminate();
        }

        public void OnCompleted()
        {
            observer.OnCompleted();
            DisposeSubscription();
        }

        public void OnError(Exception error)
        {
            try
            {
                observer.OnError(error);
            }
            catch (Exception ex)
            {
                ExceptionHelpers.ThrowIfFatal(ex);
            }
            finally
            {
                DisposeSubscription();
            }
        }

        public void OnNext(T value)
        {
            try
            {
                observer.OnNext(value);
            }
            catch (Exception ex)
            {
                // exceptions of subscribers are ignored, as UpdateManager did before; this also covers custom trackers
                ExceptionHelpers.ThrowIfFatal(ex);
            }
        }

        private void Terminate()
        {
            if (Interlocked.Exchange(ref _terminated, 1) == 0)
            {
                onTerminate();
            }
        }
    }
}
