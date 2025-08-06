using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PasswordToggle : MonoBehaviour
{
    public TMP_InputField passwordField; // Ссылка на TMP Input Field (если используете обычный InputField, поменяйте тип)
    public Image eyeIcon; // Иконка глаза
    public Sprite eyeOpenIcon; // Иконка открытого глаза
    public Sprite eyeClosedIcon; // Иконка закрытого глаза

    private bool isPasswordVisible = false;

    // Вызывается при нажатии на иконку глаза
    public void TogglePasswordVisibility()
    {
        isPasswordVisible = !isPasswordVisible;

        if (isPasswordVisible)
        {
            passwordField.contentType = TMP_InputField.ContentType.Standard; // Показывать текст
            eyeIcon.sprite = eyeOpenIcon; // Меняем иконку
        }
        else
        {
            passwordField.contentType = TMP_InputField.ContentType.Password; // Скрывать текст
            eyeIcon.sprite = eyeClosedIcon; // Меняем иконку
        }

        passwordField.ForceLabelUpdate(); // Обновляем отображение текста
    }
}
