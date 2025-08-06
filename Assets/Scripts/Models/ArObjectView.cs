using UnityEngine;

namespace ARLibrary
{
    public class ArObjectView : MonoBehaviour
    {
        [SerializeField]
        private Transform arEducationObjectTransform;

        public float minScale = 0.5f;
        public float maxScale = 2f;

        private void Awake()
        {
            arEducationObjectTransform.localScale = transform.localScale;
        }


    }
}