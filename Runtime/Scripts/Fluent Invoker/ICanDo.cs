using UnityEngine;

namespace HHG.Common.Runtime
{
	public interface ICanDo<T>
    {
		Coroutine Do(System.Action<T> action, T arg = default);
	} 
}