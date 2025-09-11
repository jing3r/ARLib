// Устаревший класс, заменён классами View

using System.Collections.Generic;
using UnityEngine;

namespace ARLibrary
{
    public class PoolingEmptyCells: MonoBehaviour
    {
        [SerializeField, Header("База данных объектов")]
        private EducationObjectData educationObjectData;

        [SerializeField, Header("База данных разделов")]
        private ChapterData chapterData;

        [Header("Родитель размещения пула объектов")]
        [Space(10f), SerializeField]
        public Transform cellParentPool;

        [SerializeField]
        public Transform chapterParentPool;

        private void Awake()
        {
            // CreateEmptyCell();
            // CreateEmptyChapterCell();
        }

        private void CreateEmptyCell()
        {
            for (int i = 0; i < educationObjectData.educationObject.Count; i++)
            {
                GameObject EducationObjCell = Resources.Load<GameObject>(SaveStringPath.emptyModelCellView);

                GameObject cell = Instantiate(EducationObjCell, cellParentPool.transform.position, Quaternion.identity);
                
                cell.transform.parent = cellParentPool.transform;
                cell.transform.localScale = Vector3.one;

                cell.AddComponent<AssignmentToChapter>();
            }
        }

        private void CreateEmptyChapterCell()
        {
            for (int i = 0; i < chapterData.chapter.Count; i++)
            {
                GameObject chapterCell = Resources.Load<GameObject>(SaveStringPath.emptyChapterCellView);

                GameObject cell = Instantiate(chapterCell, chapterParentPool.transform.position, Quaternion.identity);

                cell.transform.parent = chapterParentPool.transform;
                cell.transform.localScale = Vector3.one;

                cell.AddComponent<AssignmentToChapter>();
            }
        }
    }
}