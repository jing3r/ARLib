using System.Collections;
using UnityEngine;

namespace ARLibrary
{
    /// <summary>
    /// Отвечает за загрузку, создание и размещение AR-объектов.
    /// Выполняет команды от внешних контроллеров.
    /// </summary>
    public sealed class ARObjectFactory : MonoBehaviour, ICustomizableFunc
    {
        [Header("Scene References")]
        [SerializeField] private Transform parent;
        
        [Header("Fallback Placement Settings")]
        [Tooltip("Какую долю ширины экрана должен занимать объект при fallback-размещении")]
        [Range(0.1f, 1.5f)] public float targetScreenWidthFill = 0.8f;
        [Tooltip("Вертикальное смещение от центра экрана при fallback-размещении")]
        [Range(-0.5f, 0.5f)] public float verticalOffset = -0.1f;
        
        public GameObject ARObjectPrefab { get; private set; } 
        public bool IsReady { get; private set; } = false;
        
        private Camera _mainCamera;
        private bool _isObjectPlaced = false;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        public void Start()
        {
            StartCoroutine(LoadAndInstantiateARObject());
        }

        private IEnumerator LoadAndInstantiateARObject()
        {
            yield return new WaitForSeconds(0.5f);
            
            string path = SaveStringPath.PathEducationObject + IndexStorage.instance.idObject;
            GameObject arPrefabResource = Resources.Load<GameObject>(path);

            if (arPrefabResource != null)
            {
                ARObjectPrefab = Instantiate(arPrefabResource, parent.position, Quaternion.identity);
                ARObjectPrefab.transform.parent = parent;
                IsReady = true;
            }
            else
            {
                Debug.LogError($"[ARObjectFactory] Failed to load AR prefab from path: {path}");
            }
        }
        
        public void RenderObject()
        {
            if (_isObjectPlaced) return;
            _isObjectPlaced = true;
            
            ICustomizableFunc.SetOnStoriesSwitch();
        }
        
        public void PlaceObjectForDebug()
        {
            if (_isObjectPlaced) return;
            _isObjectPlaced = true;

            PlaceObjectInFrontOfCamera(ARObjectPrefab, targetScreenWidthFill, verticalOffset);
            ICustomizableFunc.SetOnStoriesSwitch();
        }

        private void PlaceObjectInFrontOfCamera(GameObject objectToPlace, float screenWidthFill, float yOffset)
        {
            if (objectToPlace == null || _mainCamera == null) return;
            
            var collider = objectToPlace.GetComponent<Collider>();
            if (collider == null)
            {
                Debug.LogError("[ARObjectFactory] Object is missing a Collider component.", objectToPlace);
                return;
            }
            
            float objectWidth = collider.bounds.size.x;
            if (Mathf.Approximately(objectWidth, 0))
            {
                Debug.LogWarning("[ARObjectFactory] Object width is zero. Fallback placement might be incorrect.", objectToPlace);
                return;
            }
            
            float horizontalFov = Camera.VerticalToHorizontalFieldOfView(_mainCamera.fieldOfView, _mainCamera.aspect);
            float requiredDistance = (objectWidth / 2.0f) / Mathf.Tan(horizontalFov * 0.5f * Mathf.Deg2Rad) / screenWidthFill;
            Vector3 viewportPosition = new Vector3(0.5f, 0.5f + yOffset, requiredDistance);
            
            objectToPlace.transform.position = _mainCamera.ViewportToWorldPoint(viewportPosition);
            
            var lookAtPosition = new Vector3(_mainCamera.transform.position.x, objectToPlace.transform.position.y, _mainCamera.transform.position.z);
            objectToPlace.transform.LookAt(lookAtPosition);
        }
    }
}