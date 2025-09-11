// Устаревший класс, заменён ChaptersView.cs

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class ChapterCellView : MonoBehaviour
    {
        [SerializeField]
        private ChapterData chapterData;

        private UIButtonMainMenu uiButtonMainMenu;
        private PoolingEmptyCells poolingEmptyCells;

        [SerializeField]
        private ChapterContentView chapterContentView;

        [Header("Массивы полей под заполнение")]
        private TextMeshProUGUI[] titleText;
        private Button[] buttons;
        private AssignmentToChapter[] assignmentToChapter;

        private void Awake()
        {
            poolingEmptyCells = FindObjectOfType<PoolingEmptyCells>();
            uiButtonMainMenu = FindObjectOfType<UIButtonMainMenu>();
        }

        private void Start()
        {
            titleText = poolingEmptyCells.chapterParentPool.GetComponentsInChildren<TextMeshProUGUI>();
            buttons = poolingEmptyCells.chapterParentPool.GetComponentsInChildren<Button>();
            assignmentToChapter = poolingEmptyCells.chapterParentPool.GetComponentsInChildren<AssignmentToChapter>();

            SetData();
        }

        private void SetData()
        {
            SetText(titleText);
            SetButton(buttons);
            SetAssignment(assignmentToChapter);
        }

        private void SetText(TextMeshProUGUI[] titleText)
        {
            foreach (var item in titleText)
            {
                item.text = chapterData.chapter[Array.IndexOf(titleText, item)].ChapterTitle;
            }
        }

        private void SetButton(Button[] buttons)
        {
            // foreach (Button item in buttons)
            // {
            //     int index = Array.IndexOf(buttons, item);

            //     item.onClick.AddListener(() => uiButtonMainMenu.TransitionChapterPanel());
            //     item.onClick.AddListener(() => IndexStorage.instance.currentChapter = assignmentToChapter[index].chapter);
            //     // item.onClick.AddListener(() => chapterContentView.UpdateDate());
            // }
        }

        private void SetAssignment(AssignmentToChapter[] assignmentToChapters)
        {
            foreach (AssignmentToChapter item in assignmentToChapters)
            {
                item.chapter = chapterData.chapter[Array.IndexOf(assignmentToChapters, item)].ChapterTitle;
            }
        }
    }
}