using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using ARLibrary.ApiService;

namespace ARLibrary
{
    public class RegistrationPanelHandler : MonoBehaviour, ICustomizableSound
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private TMP_InputField ageInputField;
        [SerializeField] private TMP_InputField emailInputField;
        [SerializeField] private TMP_InputField passwordInputField;
        [SerializeField] private TMP_InputField repeatPasswordInputField;

        [Header("Error Texts")]
        [SerializeField] private TextMeshProUGUI emailErrorText;
        [SerializeField] private TextMeshProUGUI passwordLengthErrorText;
        [SerializeField] private TextMeshProUGUI passwordMismatchErrorText;

        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        private const int MIN_PASSWORD_LENGTH = 6;

        private void OnEnable()
        {
            HideAllErrors();
        }

        private void HideAllErrors()
        {
            if (emailErrorText != null) emailErrorText.gameObject.SetActive(false);
            if (passwordLengthErrorText != null) passwordLengthErrorText.gameObject.SetActive(false);
            if (passwordMismatchErrorText != null) passwordMismatchErrorText.gameObject.SetActive(false);
        }

        public async void ValidateAndRegister()
        {
            HideAllErrors();
            if (!IsInputValid()) return;

            var registrationData = new RegistrationRequest
            {
                Email = emailInputField.text,
                Password = passwordInputField.text,
                Name = nameInputField.text,
                Age = int.TryParse(ageInputField.text, out int age) ? age : 0,
                Preferences = new List<int>()
            };

            // TODO: Показать индикатор загрузки
            bool success = await ARLibrary.ApiService.ApiService.Instance.RegisterUserAsync(registrationData);
            // TODO: Скрыть индикатор загрузки

            if (success)
            {
                ICustomizableSound.SetOnButtonClick();
                
                // Передаем email на следующий экран для подтверждения
                OneOffCodePanelHandler.EmailForConfirmation = registrationData.Email;

                if (uiButtonMainMenu != null)
                {
                    uiButtonMainMenu.TransitionOneOffCodePanel();
                }
            }
            else
            {
                // TODO: Показать ошибку (например, "Email уже используется")
            }
        }

        private bool IsInputValid()
        {
            bool isValid = true;
            string email = emailInputField.text;
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                if (emailErrorText != null) emailErrorText.gameObject.SetActive(true);
                isValid = false;
            }

            string password = passwordInputField.text;
            if (string.IsNullOrWhiteSpace(password) || password.Length < MIN_PASSWORD_LENGTH)
            {
                if (passwordLengthErrorText != null) passwordLengthErrorText.gameObject.SetActive(true);
                isValid = false;
            }

            string repeatPassword = repeatPasswordInputField.text;
            if (password != repeatPassword)
            {
                if (passwordMismatchErrorText != null) passwordMismatchErrorText.gameObject.SetActive(true);
                isValid = false;
            }

            return isValid;
        }
    }
}