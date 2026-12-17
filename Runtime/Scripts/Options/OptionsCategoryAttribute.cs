namespace HHG.Common.Runtime
{
    [System.AttributeUsage(System.AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public class OptionsCategoryAttribute : System.Attribute
    {
        public string Category => category;

        private string category;

        public OptionsCategoryAttribute(string category)
        {
            this.category = category;
        }
    }
}