using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class EducationContentView : MonoBehaviour
    {
        [SerializeField]
        private EducationObjectData educationObjectData;

        private EducationData educationData => educationObjectData.educationObject[IndexStorage.instance.idObject].EducationData;

        [SerializeField]
        private TextMeshProUGUI headerText, chapterText, educationText;

        [SerializeField]
        private Image iconEducationObject;

        public void UpdateDate()
        {
            GetHeader();
            GetChapter();
            GetEducationText();

            SetAllText();
            SetIconObject();
        }

        private string GetHeader()
        {
            string header = educationObjectData.educationObject[IndexStorage.instance.idObject].ModelName;
            return header;
        }

        private string GetChapter() 
        {
            string chapter = educationData.ChapterText;
            return chapter;
        }

        private string GetEducationText()
        {
            string educationText = educationData.EducationText;
            return educationText;
        }

        public void SetAllText()
        {
            headerText.text = GetHeader();
            chapterText.text = GetChapter();
            educationText.text = GetEducationText();
        }

        private Image SetIconObject()
        {
            if (iconEducationObject == null) return null;

            iconEducationObject.sprite = educationObjectData.educationObject[IndexStorage.instance.idObject].EducationImageSprite;
            return iconEducationObject;
        }
    }
}