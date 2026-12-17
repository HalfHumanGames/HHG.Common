using System.Linq;
using System.Reflection;

namespace HHG.Common.Runtime
{
    public static class TypeUtil
    {
        public static System.Type FindType(string className)
        {
            // Get all loaded assemblies
            Assembly[] assemblies = System.AppDomain.CurrentDomain.GetAssemblies();

            // Search through each assembly for the type
            foreach (Assembly assembly in assemblies)
            {
                // Get all types in the assembly
                System.Type[] types = assembly.GetTypes();

                // Search for the type by name
                System.Type type = types.FirstOrDefault(t => t.Name.Equals(className));

                if (type != null)
                {
                    return type; // Found the type
                }
            }

            return null; // Type not found
        }
    }
}