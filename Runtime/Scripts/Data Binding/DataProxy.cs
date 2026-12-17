using System.Collections.Generic;

namespace HHG.Common.Runtime
{
    public class DataProxy<T> : IDataProxy<T>
    {
        private readonly System.Func<T> getter;
        private readonly System.Action<T> setter;
        private readonly List<DataBinding<T>> bindings = new List<DataBinding<T>>();

        public T Value
        {
            get => getter();
            set
            {
                setter(value);
                foreach (DataBinding<T> binding in bindings)
                {
                    binding.Set(value);
                }
            }
        }

        public object WeakValue { get => Value; set => Value = (T)value; }

        public DataProxy(System.Func<T> get, System.Action<T> set)
        {
            getter = get;
            setter = set;
        }

        public IDataProxy WeakBind(System.Action<object> bind = null) => Bind(o => bind(o));

        public IDataProxy<T> Bind(System.Action<T> bind = null)
        {
            DataBinding<T> binding = new DataBinding<T>(this, bind);
            binding.Set(getter());
            bindings.Add(binding);
            return binding;
        }

        internal void Unbind(DataBinding<T> binding) => bindings.Remove(binding);

        public void Release() { }

        public override string ToString() => Value.ToString();

        public static implicit operator T(DataProxy<T> proxy) => proxy == null ? default : proxy.getter();
    }
}