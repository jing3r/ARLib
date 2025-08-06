using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class LoginPanelHandler : MonoBehaviour, ICustomizableSound
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInputField;
        [SerializeField] private TMP_InputField passwordInputField;

        [Header("Error Texts")]
        [SerializeField] private TextMeshProUGUI loginErrorText;

        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        private const int MIN_PASSWORD_LENGTH = 6; // плейсхолдерная  проверка

        void Start()
        {
            HideError();
        }

        private void HideError()
        {
            if (loginErrorText != null)
            {
                loginErrorText.gameObject.SetActive(false);
            }
        }

        private void ShowError()
        {
            if (loginErrorText != null)
            {
                loginErrorText.gameObject.SetActive(true);
            }
        }

        public void AttemptLogin()
        {
            HideError();

            string email = emailInputField.text;
            string password = passwordInputField.text;

            // --- TODO: Backend Integration ---
            // Ниже - плейсхолдер-логика:
            bool isEmailFormatValid = !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            bool isPasswordLengthValid = !string.IsNullOrWhiteSpace(password) && password.Length >= MIN_PASSWORD_LENGTH;

            bool validationFailed = !isEmailFormatValid || !isPasswordLengthValid;

            if (validationFailed)
            {
                ShowError();
            }
            else
            {
                // --- TODO: Backend Integration ---
                // TODO: Установить текущего пользователя

                ICustomizableSound.SetOnButtonClick();
                if (uiButtonMainMenu != null)
                {
                    uiButtonMainMenu.TransitionMainPanel();
                }
            }
        }
    }
}