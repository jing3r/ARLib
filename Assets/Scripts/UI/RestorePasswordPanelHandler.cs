using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class RestorePasswordPanelHandler : MonoBehaviour, ICustomizableSound
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInputField;

        [Header("Error Texts")]
        [SerializeField] private TextMeshProUGUI emailErrorText;

        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        void Start()
        {
            HideError();
        }

        public void HideError()
        {
            if (emailErrorText != null)
            {
                emailErrorText.gameObject.SetActive(false);
            }
        }

        private void ShowError()
        {
            if (emailErrorText != null)
            {
                emailErrorText.gameObject.SetActive(true);
            }
        }

        public void AttemptRestore()
        {
            HideError();

            string email = emailInputField.text;

            // --- TODO: Backend Integration ---
            // Ниже - плейсхолдер:
            bool isEmailFormatValid = !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!isEmailFormatValid)
            {
                ShowError();
            }
            else
            {
                // --- TODO: Backend Integration ---

                ICustomizableSound.SetOnButtonClick();

                if (uiButtonMainMenu != null)
                {
                    uiButtonMainMenu.TransitionOneOffCodePanel();
                }
            }
        }
    }
}