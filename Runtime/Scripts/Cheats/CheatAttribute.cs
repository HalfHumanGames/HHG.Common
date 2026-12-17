#if HHG_INPUTSYSTEM
using UnityEngine.InputSystem;

namespace HHG.Common.Runtime
{
    [System.AttributeUsage(System.AttributeTargets.Method)]
    public class CheatAttribute : System.Attribute
    {
        public Key Key { get; }
        public string Description { get; }

        public CheatAttribute(Key key, string description = "")
        {
            Key = key;
            Description = description;
        }
    }
}
#endif