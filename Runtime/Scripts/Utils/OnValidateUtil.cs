#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace HHG.Common.Runtime
{
    public static class OnValidateUtil
    {
        // Unity refuses SendMessage during OnValidate, so work that loads assets
        // (and wakes the renderers inside them) has to run after OnValidate returns.
        // Import workers are skipped since serialized results are already up to date.
        public static void Defer(Object owner, System.Action action)
        {
#if UNITY_EDITOR
            if (AssetDatabase.IsAssetImportWorkerProcess())
            {
                return;
            }

            EditorApplication.delayCall += () =>
            {
                if (owner != null)
                {
                    action();
                }
            };
#endif
        }
    }
}
