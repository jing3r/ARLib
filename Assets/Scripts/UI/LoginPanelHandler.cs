using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using ARLibrary.ApiService;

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

        private void OnEnable()
        {
            HideError();
        }

        private void HideError()
        {
            if (loginErrorText != null) loginErrorText.gameObject.SetActive(false);
        }

        private void ShowError(string message)
        {
            if (loginErrorText != null)
            {
                loginErrorText.text = message;
                loginErrorText.gameObject.SetActive(true);
            }
        }
        
        public async void AttemptLogin()
        {
            HideError();
            
            string email = emailInputField.text;
            string password = passwordInputField.text;

            bool isEmailFormatValid = !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            bool isPasswordValid = !string.IsNullOrWhiteSpace(password);
            
            if (!isEmailFormatValid || !isPasswordValid)
            {
                ShowError("Неверный формат email или пароля.");
                return;
            }

            // TODO: Показать пользователю индикатор загрузки
            
            bool success = await ARLibrary.ApiService.ApiService.Instance.LoginAsync(email, password);
            
            // TODO: Скрыть индикатор загрузки

            if (success)
            {
                ICustomizableSound.SetOnButtonClick();
                if (uiButtonMainMenu != null)
                {
                    uiButtonMainMenu.TransitionMainPanel();
                }
            }
            else
            {
                ShowError("Неверный email или пароль.");
            }
        }
    }
}