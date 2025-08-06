using UnityEngine;

namespace ARLibrary
{
    [CreateAssetMenu(fileName = "NewEducationData", menuName = "Data/Create Education Data")]
    public class EducationData: ScriptableObject
    {
        private string headerText;
        public string HeaderText => headerText;

        [SerializeField]
        private string chapterText;
        public string ChapterText => chapterText;

        [SerializeField, TextArea(minLines: 1, maxLines: 30)] 
        private string educationText;
        public string EducationText => educationText;
    }
}