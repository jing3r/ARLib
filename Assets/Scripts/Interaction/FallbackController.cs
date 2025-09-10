using UnityEngine;
using System.Collections;
using System.Reflection;

namespace ARLibrary
{
    /// <summary>
    /// Мгновенно проверяет, смогла ли Vuforia инициализировать трекинг пространства.
    /// Если нет, немедленно запускает fallback-механизм размещения объекта.
    /// </summary>
    public class FallbackController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private ARObjectFactory arObjectFactory;
        
        private IEnumerator Start()
        {
            while (arObjectFactory.IsReady == false)
            {
                yield return null;
            }

            yield return new WaitForSeconds(1.0f);
            
            CheckVuforiaInitialization();
        }

        private void CheckVuforiaInitialization()
        {
            var vuforiaRuntimeType = System.Type.GetType("Vuforia.VuforiaRuntime,Vuforia.Unity.Engine");
            if (vuforiaRuntimeType == null)
            {
                Debug.LogWarning("VuforiaRuntime type not found. Triggering fallback.");
                arObjectFactory.PlaceObjectForDebug();
                return;
            }
            
            var runtimeInstanceProperty = vuforiaRuntimeType.GetProperty("Instance");
            object vuforiaRuntimeInstance = runtimeInstanceProperty.GetValue(null);

            var deviceTrackerProperty = vuforiaRuntimeType.GetProperty("DeviceTracker");
            object deviceTrackerInstance = deviceTrackerProperty.GetValue(vuforiaRuntimeInstance);
            
            if (IsTrackerActive(deviceTrackerInstance))
            {
                Debug.Log("Vuforia Device Tracker is active. AR is supported.");
            }
            else
            {
                Debug.LogWarning("Vuforia Device Tracker is not active. Triggering fallback.");
                arObjectFactory.PlaceObjectForDebug();
            }
        }

        private bool IsTrackerActive(object trackerInstance)
        {
            if (trackerInstance == null) return false;
            
            var isTrackedProperty = trackerInstance.GetType().GetProperty("IsActive");
            if (isTrackedProperty == null) return false;

            return (bool)isTrackedProperty.GetValue(trackerInstance);
        }
    }
}