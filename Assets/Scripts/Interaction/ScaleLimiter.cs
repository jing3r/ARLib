using UnityEngine;

namespace ARLibrary
{
    /// <summary>
    /// Ограничивает масштаб (localScale) этого GameObject в заданных пределах.
    /// Работает в паре с любым компонентом, изменяющим масштаб (например, LeanPinchScale).
    /// </summary>
    public class ScaleLimiter : MonoBehaviour
    {
        [Tooltip("Множители для минимального и максимального масштаба относительно начального размера.")]
        [SerializeField]
        private Vector2 scaleLimits = new Vector2(0.5f, 2.0f);

        private float minMagnitude;
        private float maxMagnitude;

        private void Start()
        {
            float initialMagnitude = transform.localScale.magnitude;
            minMagnitude = initialMagnitude * scaleLimits.x;
            maxMagnitude = initialMagnitude * scaleLimits.y;
        }

        // LateUpdate гарантирует, что наша проверка сработает ПОСЛЕ
        // того, как другие скрипты изменили масштаб в своем Update.
        private void LateUpdate()
        {
            float currentMagnitude = transform.localScale.magnitude;

            if (currentMagnitude > maxMagnitude)
            {
                transform.localScale = transform.localScale.normalized * maxMagnitude;
            }
            else if (currentMagnitude < minMagnitude)
            {
                transform.localScale = transform.localScale.normalized * minMagnitude;
            }
        }
    }
}