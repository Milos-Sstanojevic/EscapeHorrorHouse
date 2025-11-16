using UnityEngine;

namespace SDK
{
    public static class TransformExtension
    {
        public static void DestroyImmediateChildren(this Transform transform)
        {
            while(transform.childCount > 0)
                Object.DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }
}