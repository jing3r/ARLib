// Устаревший класс, заменён PreferencesSelectionView.Cs

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class ChapterPreferensesCellView : MonoBehaviour
    {
        [SerializeField]
        private ChapterData chapterData;

        private UIButtonMainMenu uIButtonMainMenu;

        [SerializeField]
        private List<GameObject> preferense;

        [Header("Массивы полей под заполнение")]
        private TextMeshProUGUI[] titleText;
        private Button[] buttons;

        private void Awake()
        {
            uIButtonMainMenu = FindObjectOfType<UIButtonMainMenu>();
        }

        private void Start()
        {
            SetData();
        }

        private void SetData()
        {
            titleText = GetComponentsInChildren<TextMeshProUGUI>();

            SetText(titleText);
        }

        private void SetText(TextMeshProUGUI[] titleText)
        {
            foreach (TextMeshProUGUI item in titleText)
            {
                item.text = chapterData.chapter[Array.IndexOf(titleText, item)].ChapterTitle;
            }
        }

        private void SetButton(Button[] buttons)
        {
            foreach (Button item in buttons)
            {
                int index = Array.IndexOf(buttons, item);

                //item.onClick.AddListener(() => uIButtonMainMenu.TransitionMainPanel());
            }
        }
    }
}