using UnityEngine;

namespace ARLibrary
{
    [CreateAssetMenu(fileName = "QuizData", menuName = "Data/Create Quiz Data")]
    public class QuizData : ScriptableObject
    {
        public Quiz[] quiz;
    }

    [System.Serializable]
    public class Quiz
    {
        [SerializeField, TextArea(3, 6)]
        public string question;
        public string[] answer;
        public int numberCorrectAnswer;
    }
}
