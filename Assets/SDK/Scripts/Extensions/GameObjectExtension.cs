using UnityEngine;

namespace SDK
{
    public static class GameObjectExtension
    {
        public static void SetEditorModeOnly(this GameObject gameObject)
        {
            if(Application.isPlaying)
                Object.DestroyImmediate(gameObject);
            else
                gameObject.hideFlags |= HideFlags.DontSaveInBuild;
        }
    }
}