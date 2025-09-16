using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using R3;

public class R3TimerProvider
{
    public async UniTask StartTimer(System.TimeSpan interval, System.Action tick, CancellationToken ct)
    {
        await foreach (var _ in Observable.Timer(interval).ToAsyncEnumerable().WithCancellation(ct))
        {
            tick();
        }
    }
}