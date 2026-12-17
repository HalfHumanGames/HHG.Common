using System.Reflection;
using UnityEngine;

namespace HHG.Common.Runtime
{
    public class DropdownAttribute : PropertyAttribute
    {
        public System.Type Type => type;
        public System.Func<object, bool> Filter => filter;

        private System.Type type;
        private System.Func<object, bool> filter;

        public DropdownAttribute()
        {

        }

        public DropdownAttribute(System.Type typeFilter)
        {
            type = typeFilter;
        }

        public DropdownAttribute(System.Type typeFilter, string getter) : this(typeFilter)
        {
            if (!string.IsNullOrEmpty(getter))
            {
                PropertyInfo property = type.GetProperty(getter);

                if (property != null && property.GetGetMethod() is MethodInfo method)
                {
                    filter = obj => (bool)method.Invoke(obj, null);
                }
            }
            else
            {
                filter = _ => true;
            }
        }
    }
}