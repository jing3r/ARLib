using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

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
        [SerializeField] private SaveLoadSystem saveLoadSystem;
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;

        private const int MIN_PASSWORD_LENGTH = 6;

        void Start()
        {
            HideAllErrors();
        }

        private void HideAllErrors()
        {
            if (emailErrorText != null) emailErrorText.gameObject.SetActive(false);
            if (passwordLengthErrorText != null) passwordLengthErrorText.gameObject.SetActive(false);
            if (passwordMismatchErrorText != null) passwordMismatchErrorText.gameObject.SetActive(false);
        }

        // Вызывается кнопкой "Зарегистрироваться"
        public void ValidateAndRegister()
        {
            HideAllErrors();

            bool isValid = true;

            // --- Валидация Email (Placeholder) ---
            string email = emailInputField.text;
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                if (emailErrorText != null) emailErrorText.gameObject.SetActive(true);
                isValid = false;
            }

            // --- Валидация Пароля (длина - Placeholder) ---
            string password = passwordInputField.text;
            if (string.IsNullOrWhiteSpace(password) || password.Length < MIN_PASSWORD_LENGTH)
            {
                if (passwordLengthErrorText != null) passwordLengthErrorText.gameObject.SetActive(true);
                isValid = false;
            }

            // --- Валидация Пароля (совпадение) ---
            string repeatPassword = repeatPasswordInputField.text;
            if (!string.IsNullOrWhiteSpace(password) && !string.IsNullOrWhiteSpace(repeatPassword) && password != repeatPassword)
            {
                 if (passwordMismatchErrorText != null) passwordMismatchErrorText.gameObject.SetActive(true);
                 isValid = false;
            }

            // Имя и Возраст не валидируются по текущему ТЗ

            if (isValid)
            {
                // --- TODO: Backend Integration ---
                // На этом этапе нужно отправить данные на сервер для реальной регистрации
                // и получить ответ (успех/ошибка/валидационный код).
                // Локальное сохранение ниже - это placeholder.

                // Собираем данные для локального сохранения (Placeholder)
                string name = nameInputField.text;
                string ageText = ageInputField.text;
                int age = 0;
                if (!string.IsNullOrWhiteSpace(ageText))
                {
                     int.TryParse(ageText, out age);
                }

                // Локальное сохранение данных (Placeholder)
                if (saveLoadSystem != null)
                {
                    saveLoadSystem.SaveToFile(name, age, email, password);
                }

                ICustomizableSound.SetOnButtonClick();

                // Переход на главную панель после локального "успеха"
                if (uiButtonMainMenu != null)
                {
                    uiButtonMainMenu.TransitionMainPanel();
                }
            }
            // Если isValid == false, ошибки уже показаны, переход не происходит.
        }
    }
}