using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ToggleMenu : MonoBehaviour
{
    public GameObject menuPanel; // Панель с меню, которую нужно показать или скрыть
    public Button toggleButton;  // Кнопка для открытия/закрытия меню

    private bool isMenuVisible = false; // Состояние меню (открыто или закрыто)

    void Start()
    {
        // Подписка на событие нажатия кнопки
        toggleButton.onClick.AddListener(ToggleMenuVisibility);
        
        // Скрываем меню при старте
        menuPanel.SetActive(false);
    }

    void ToggleMenuVisibility()
    {
        // Переключаем видимость меню
        isMenuVisible = !isMenuVisible;
        menuPanel.SetActive(isMenuVisible);
    }
}
