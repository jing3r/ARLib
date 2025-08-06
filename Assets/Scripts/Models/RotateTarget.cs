using UnityEngine;

namespace ARLibrary
{
    public class RotateTarget : MonoBehaviour
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private float speedRotation;

        void FixedUpdate()
        {
            target.Rotate(0f, 0f, speedRotation);
        }
    }
}