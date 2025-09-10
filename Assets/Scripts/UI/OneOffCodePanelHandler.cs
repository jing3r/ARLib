using TMPro;
using UnityEngine;
using System.Collections.Generic;

namespace ARLibrary
{
    public class OneOffCodePanelHandler : MonoBehaviour, ICustomizableSound
    {
        [Header("Code Input Fields")]
        [SerializeField] private List<TMP_InputField> codeInputFields;
        [Header("Error Texts")]
        [SerializeField] private TextMeshProUGUI codeErrorText;
        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        // Статическое поле для получения email с экрана регистрации/восстановления пароля.
        public static string EmailForConfirmation;

        private void OnEnable()
        {
            HideError();
            ClearInputFields();
            if (codeInputFields != null && codeInputFields.Count > 0)
            {
                codeInputFields[0].Select();
            }
        }

        private void Start()
        {
            if (codeInputFields != null)
            {
                for (int i = 0; i < codeInputFields.Count; i++)
                {
                    int index = i;
                    codeInputFields[index].onValueChanged.AddListener((value) => OnCodeInputFieldChanged(index, value));
                }
            }
        }
        
        void OnDestroy()
        {
            if (codeInputFields != null)
            {
                 foreach (var field in codeInputFields)
                 {
                     if (field != null) field.onValueChanged.RemoveAllListeners();
                 }
            }
        }

        private void OnCodeInputFieldChanged(int index, string value)
        {
            HideError();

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

        private void CheckAllFieldsFilled()
        {
             if (codeInputFields == null) return;
             
             string enteredCode = "";
             foreach (var field in codeInputFields)
             {
                 if (string.IsNullOrEmpty(field.text) || !char.IsDigit(field.text[0])) return;
                 enteredCode += field.text;
             }
             
             // Если код собран, вызываем валидацию
             if(enteredCode.Length == codeInputFields.Count)
             {
                AttemptCodeValidation(enteredCode);
             }
        }

        private async void AttemptCodeValidation(string code)
        {
            if (string.IsNullOrEmpty(EmailForConfirmation))
            {
                Debug.LogError("Email для подтверждения не был установлен!");
                ShowError();
                return;
            }

            // TODO: Показать индикатор загрузки
            bool success = await ARLibrary.ApiService.ApiService.Instance.ConfirmEmailAsync(EmailForConfirmation, code);
            // TODO: Скрыть индикатор загрузки

            if (success)
            {
                ICustomizableSound.SetOnButtonClick();
                if (uiButtonMainMenu != null)
                {
                    // После успешного подтверждения отправляем пользователя на экран ВХОДА
                    uiButtonMainMenu.TransitionAppLoginPanel();
                }
            }
            else
            {
                ShowError();
                ClearInputFields();
                if (codeInputFields != null && codeInputFields.Count > 0)
                {
                    codeInputFields[0].Select();
                }
            }
        }

        public void SendCodeAgain()
        {
            ICustomizableSound.SetOnButtonClick();
            // TODO: Реализовать логику повторной отправки кода (вызов ApiService)
            HideError();
            ClearInputFields();
        }

        private void HideError()
        {
            if (codeErrorText != null) codeErrorText.gameObject.SetActive(false);
        }

        private void ShowError()
        {
            if (codeErrorText != null) codeErrorText.gameObject.SetActive(true);
        }

        private void ClearInputFields()
        {
             if (codeInputFields != null)
             {
                 foreach (var field in codeInputFields)
                 {
                     if (field != null) field.text = "";
                 }
             }
        }
    }
}