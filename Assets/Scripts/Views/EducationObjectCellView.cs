// Устаревший класс, заменён RecommendedView.cs

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class EducationObjectCellView : MonoBehaviour
    {
        [SerializeField]
        private EducationObjectData educationObjectData;

        private PoolingEmptyCells poolingEmptyCells;
        private UIButtonMainMenu uIButtonMainMenu;

        [SerializeField]
        private EducationContentView educationContentView;

        [Header("Массивы полей под заполнение")]
        private TextMeshProUGUI[] titleText;
        private Image[] imageIcon;
        private Button[] buttons;
        private AssignmentToChapter[] assignmentToChapters;

        private int currentIconIndex = 0;

        private void Awake()
        {
            poolingEmptyCells = FindObjectOfType<PoolingEmptyCells>();
            uIButtonMainMenu = FindObjectOfType<UIButtonMainMenu>();
        }

        private void Start()
        {
            titleText = poolingEmptyCells.cellParentPool.GetComponentsInChildren<TextMeshProUGUI>();
            imageIcon = poolingEmptyCells.cellParentPool.GetComponentsInChildren<Image>();
            buttons = poolingEmptyCells.cellParentPool.GetComponentsInChildren<Button>();
            assignmentToChapters = poolingEmptyCells.cellParentPool.GetComponentsInChildren<AssignmentToChapter>();

            SetData();
        }

        private void SetData()
        {
            SetText(titleText);
            SetIcon(imageIcon);
            SetButton(buttons);
            SetAssignment(assignmentToChapters);
        }

        private void SetText(TextMeshProUGUI[] titleText)
        {
            foreach (TextMeshProUGUI item in titleText)
            {
                int index = Array.IndexOf(titleText, item);
                item.text = educationObjectData.educationObject[index].ModelName;
            }
        }

        private void SetIcon(Image[] imageIcon)
        {
            foreach (Image item in imageIcon)
            {
                if (item.GetComponent<CellIcon>() != null)
                {
                    item.sprite = educationObjectData.educationObject[currentIconIndex].EducationImageSprite;
                    currentIconIndex++;
                }
                else
                {
                    continue;
                }
            }
        }

        private void SetButton(Button[] buttons)
        {
            foreach (Button item in buttons)
            {
                int index = Array.IndexOf(buttons, item);

                item.onClick.AddListener(() => uIButtonMainMenu.TransitionEducationObjectPanel());
                item.onClick.AddListener(() => IndexStorage.instance.idObject = index);
                item.onClick.AddListener(() => educationContentView.UpdateDate());
            }
        }

        private void SetAssignment(AssignmentToChapter[] assignmentToChapters)
        {
            foreach (AssignmentToChapter item in assignmentToChapters)
            {
                int index = Array.IndexOf(assignmentToChapters, item);
                item.chapter = educationObjectData.educationObject[index].ChapterName;
            }
        }
    }
}