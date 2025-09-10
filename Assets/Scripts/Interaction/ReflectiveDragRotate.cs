using UnityEngine;
using System.Reflection;
using System.Collections;

namespace ARLibrary
{
    /// <summary>
    /// Обеспечивает вращение объекта при перетаскивании одним пальцем.
    /// !!! ВАЖНО !!!
    /// Этот скрипт использует РЕФЛЕКСИЮ для взаимодействия с библиотекой LeanTouch
    /// как крайняя мера для обхода проблем с Assembly Definitions в проекте.
    /// </summary>
    public class ReflectiveDragRotate : MonoBehaviour
    {
        [Tooltip("Скорость вращения.")]
        public float RotationSpeed = 10.0f;

        private Camera mainCamera;
        
        // --- Кешированные результаты рефлексии для производительности ---
        private Component selectableComponent;
        private PropertyInfo isSelectedProperty;
        private MethodInfo getFingersMethod;
        private PropertyInfo screenDeltaProperty;
        private bool isReady = false;

        private void Awake()
        {
            mainCamera = Camera.main;
            try
            {
                // Получаем компонент по строке, чтобы не требовался прямой доступ к типу LeanSelectable.
                selectableComponent = GetComponent("LeanSelectable");
                isSelectedProperty = selectableComponent.GetType().GetProperty("IsSelected");
                
                // Формат строки для GetType: "Namespace.ClassName, AssemblyName"
                var leanTouchType = System.Type.GetType("Lean.Touch.LeanTouch, LeanTouch");
                var parameterTypes = new System.Type[] { typeof(bool), typeof(bool), typeof(int), typeof(bool) };
                getFingersMethod = leanTouchType.GetMethod("GetFingers", parameterTypes);

                var leanFingerType = System.Type.GetType("Lean.Touch.LeanFinger, LeanTouch");
                screenDeltaProperty = leanFingerType.GetProperty("ScreenDelta");
                
                isReady = selectableComponent != null && isSelectedProperty != null && getFingersMethod != null && screenDeltaProperty != null;
                if(!isReady) Debug.LogError("ReflectiveDragRotate: ошибка инициализации рефлексии.");
            }
            catch (System.Exception e)
            {
                isReady = false;
                Debug.LogError("Критическая ошибка при инициализации рефлексии для LeanTouch: " + e.Message);
            }
        }

        private void Update()
        {
            if (!isReady) return;

            // Аналог проверки 'selectable.IsSelected'
            bool isSelected = (bool)isSelectedProperty.GetValue(selectableComponent);
            if (!isSelected) return;

            // Аналог вызова LeanTouch.GetFingers(true, true, 0, true)
            var methodParams = new object[] { true, true, 0, true };
            var fingers = (IList)getFingersMethod.Invoke(null, methodParams); // 'null' для статического метода

            if (fingers.Count == 1)
            {
                object finger = fingers[0];
                var screenDelta = (Vector2)screenDeltaProperty.GetValue(finger);
                transform.Rotate(mainCamera.transform.up, -screenDelta.x * RotationSpeed * Time.deltaTime, Space.World);
            }
        }
    }
}