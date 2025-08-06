using UnityEngine;

namespace ARLibrary
{
    public static class ComponentExtensions
    {
        public static void Activate(this GameObject obj) => obj.gameObject.SetActive(true);
        public static void Deactivate(this GameObject obj) => obj.gameObject.SetActive(false);

    }
}
