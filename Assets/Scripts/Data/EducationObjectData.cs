using System.Collections.Generic;
using UnityEngine;

namespace ARLibrary
{
    [CreateAssetMenu(fileName = "NewObjectData", menuName = "Data/Create Object Data")]
    public class EducationObjectData : ScriptableObject
    {
        public List<EducationObject> educationObject;
    }

    [System.Serializable]
    public class EducationObject
    {
        [SerializeField]
        private string chapterName;
        public string ChapterName => chapterName;

        [SerializeField] 
        private string modelName;
        public string ModelName => modelName;

        [SerializeField] 
        private Sprite educationImageSprite;
        public Sprite EducationImageSprite => educationImageSprite;

        [SerializeField] 
        private EducationData educationData;
        public EducationData EducationData => educationData;

        [SerializeField]
        private AudioClip storyEducation;
        public AudioClip StoryEducation => storyEducation;

        [SerializeField]
        private QuizData quizData;
        public QuizData QuizData => quizData;
    }
}