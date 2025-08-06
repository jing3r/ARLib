using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ARLibrary
{
    public class ChapterContentView : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> educationObjList;

        [Header("Родитель размещения пула объектов")]
        [Space(10f), SerializeField]
        public Transform cellParentPool;

        [SerializeField]
        private TextMeshProUGUI chapterTitle;

        public void UpdateDate()
        {
            GetTitleChapter();
            GetCell();

            SetAllText();
        }

        private void GetCell()
        {
            for (int i = 0; i < cellParentPool.childCount; i++)
            {
                educationObjList.Add(cellParentPool.GetChild(i).gameObject);
            }
        }

        private string GetTitleChapter()
        {
            string chapter = IndexStorage.instance.currentChapter;
            return chapter;
        }

        public void SetAllText()
        {
            chapterTitle.text = GetTitleChapter();
        }
    }
}