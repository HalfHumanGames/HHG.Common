using UnityEngine;

namespace HHG.Common.Runtime
{
    public interface ICanAddTerminator<T> : ICanDo<T>
    {
        ICanDo<T> RepeatForever();
        ICanDo<T> Repeat(int repetitions);
        ICanDo<T> While(System.Func<bool> check);
        ICanDo<T> Until(System.Func<bool> check);

        Coroutine RepeatForever(System.Action<T> func, T arg = default);
        Coroutine Repeat(int repetitions, System.Action<T> func, T arg = default);
        Coroutine While(System.Func<bool> check, System.Action<T> func, T arg = default);
        Coroutine Until(System.Func<bool> check, System.Action<T> func, T arg = default);
    } 
}