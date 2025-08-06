using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace ARLibrary
{
    public class OneOffCodePanelHandler : MonoBehaviour, ICustomizableSound
    {
        [Header("Code Input Fields")]
        [SerializeField] private List<TMP_InputField> codeInputFields;

        [Header("Error Texts")]
        [SerializeField] private TextMeshProUGUI codeErrorText; // Для "Неверный код"

        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        void Start()
        {
            HideError();
            if (codeInputFields != null && codeInputFields.Count == 4)
            {
                for (int i = 0; i < codeInputFields.Count; i++)
                {
                    int fieldIndex = i;
                    codeInputFields[fieldIndex].onValueChanged.AddListener((value) => OnCodeInputFieldChanged(fieldIndex, value));
                }
            }
        }

        void OnDestroy()
        {
            if (codeInputFields != null)
            {
                 foreach (var inputField in codeInputFields)
                 {
                     if (inputField != null)
                     {
                         inputField.onValueChanged.RemoveAllListeners();
                     }
                 }
            }
        }

        // Обработка изменения текста в полях ввода кода
        private void OnCodeInputFieldChanged(int index, string value)
        {
            HideError();

            // Автопереключение между полями
            if (value.Length == 1 && index < codeInputFields.Count - 1)
            {
                codeInputFields[index + 1].Select();
            }
            else if (value.Length == 0 && index > 0)
            {
                 codeInputFields[index - 1].Select();
            }
             CheckAllFieldsFilled();
        }

        // Проверяет, заполнены ли все поля кода и вызывает валидацию
        private void CheckAllFieldsFilled()
        {
             if (codeInputFields == null || codeInputFields.Count != 4) return;

             string enteredCode = "";
             bool allFilledWithDigits = true;

             foreach (var inputField in codeInputFields)
             {
                 // Проверка, что поле содержит ровно одну цифру
                 if (string.IsNullOrEmpty(inputField.text) || inputField.text.Length != 1 || !char.IsDigit(inputField.text[0]))
                 {
                     allFilledWithDigits = false;
                     break;
                 }
                 enteredCode += inputField.text;
             }

             if (allFilledWithDigits)
             {
                 AttemptCodeValidation(enteredCode);
             }
        }

        private void HideError()
        {
            if (codeErrorText != null)
            {
                codeErrorText.gameObject.SetActive(false);
            }
        }

        private void ShowError()
        {
            if (codeErrorText != null)
            {
                codeErrorText.gameObject.SetActive(true);
            }
        }

        private void ClearInputFields()
        {
             if (codeInputFields != null)
             {
                 foreach (var inputField in codeInputFields)
                 {
                     if (inputField != null)
                     {
                         inputField.text = "";
                     }
                 }
             }
        }

        // Пытается выполнить валидацию введенного кода
        // --- TODO: Backend Integration ---
        // Плейсхолдер: Любые 4 цифры считаются верными
        private void AttemptCodeValidation(string code)
        {
            bool isCodeValid = true;

            // Симуляция ошибки для теста UI:
            // if (code == "1234") { isCodeValid = false; } else { isCodeValid = true; }

            if (isCodeValid)
            {
                // --- TODO: Backend Integration ---

                ICustomizableSound.SetOnButtonClick();

                if (uiButtonMainMenu != null)
                {
                    // Переход на главную панель после успешного ввода кода
                    uiButtonMainMenu.TransitionMainPanel();
                }
                ClearInputFields();
            }
            else
            {
                ShowError();
                ClearInputFields();
                // Возвращает фокус на первое поле
                 if (codeInputFields != null && codeInputFields.Count > 0)
                 {
                     codeInputFields[0].Select();
                 }
            }
        }

        public void SendCodeAgain()
        {
            ICustomizableSound.SetOnButtonClick();

            // --- TODO: Backend Integration ---

            HideError();
            ClearInputFields();
        }
    }
}