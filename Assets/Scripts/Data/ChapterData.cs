using System.Collections.Generic;
using UnityEngine;

namespace ARLibrary
{
    [CreateAssetMenu(fileName = "NewChapterData", menuName = "Data/Create Chapter Data")]
    public class ChapterData: ScriptableObject
    {
        public List<Chapter> chapter;
    }

    [System.Serializable]
    public class Chapter
    {
        [SerializeField] 
        private string chapterTitle;
        public string ChapterTitle => chapterTitle;

        [SerializeField] 
        private List<EducationObjectData> educationObject;
        public List<EducationObjectData> EducationObject => educationObject;
    }
}