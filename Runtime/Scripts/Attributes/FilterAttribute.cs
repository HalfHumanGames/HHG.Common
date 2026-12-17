using UnityEngine;

namespace HHG.Common.Runtime
{
    public class FilterAttribute : PropertyAttribute
    {
        public System.Type Type => type;

        private System.Type type;

        public FilterAttribute(System.Type typeFilter)
        {
            type = typeFilter;
        }
    }
}