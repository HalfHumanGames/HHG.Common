using UnityEngine;

namespace HHG.Common.Runtime
{
    public interface ICanAddFrequencyOrTerminator<T> : ICanAddTerminator<T>
    {
        ICanAddTerminator<T> Every(float seconds);
        ICanAddTerminator<T> Every(float seconds, bool realtime = false);
        ICanAddTerminator<T> EveryRealtime(float seconds);
        ICanAddTerminator<T> EachFrame();
        ICanAddTerminator<T> EachFixed();

        Coroutine Every(float seconds, System.Action<T> func, T arg = default);
        Coroutine Every(float seconds, bool realtime, System.Action<T> func, T arg = default);
        Coroutine EveryRealtime(float seconds, System.Action<T> func, T arg = default);
        Coroutine EachFrame(System.Action<T> func, T arg = default);
        Coroutine EachFixed(System.Action<T> func, T arg = default);
    } 
}