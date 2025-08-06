using UnityEngine;

namespace ARLibrary
{
    public class IndexStorage : MonoBehaviour
    {
        [SerializeField]
        public EducationObjectData educationObjectData;

        [SerializeField]
        public ChapterData chapterData;

        public static IndexStorage instance;

        public int idObject;
        public string currentChapter;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
    }
}
