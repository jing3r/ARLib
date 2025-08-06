using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class UIQuiz : MonoBehaviour, ICustomizableSound
    {
        [SerializeField, Header("База данных")]
        private QuizData quizData;

        private UIButtonMainMenu uiButtonMainMenu;

        private List<UIQuizColorButton> quizColors;

        [SerializeField, Header("Иконки кнопки перехода")]
        private Sprite activeButtonIcon;

        [SerializeField]
        private Sprite deactivateButtonIcon;

        [Space(15f), SerializeField]
        private TextMeshProUGUI questionText;

        [SerializeField]
        private TextMeshProUGUI[] answersText;

        [SerializeField, Header("Кнопка следующего вопроса")]
        private GameObject nextQuestion;

        [SerializeField]
        private List<GameObject> answerButton;

        private Quiz currentQuiz => quizData.quiz[currentQuestion];

        private int currentQuestion;
        private int volumeAnswer => quizData.quiz[0].answer.Length;

        public bool isCorrectAnswer;

        [Space(20f), SerializeField, Header("Кол-во правильных ответов")]
        private int point = 0;

        [SerializeField]
        private TextMeshProUGUI pointText;

        private void Start()
        {
            uiButtonMainMenu = FindObjectOfType<UIButtonMainMenu>();
            quizColors = GetComponentsInChildren<UIQuizColorButton>().ToList();

            StartQuiz();

            ResetQuiz();
        }

        private void SetQuizData(int currentQuestion)
        {
            questionText.text = currentQuiz.question;

            for (int i = 0; i < volumeAnswer; i++)
            {
                answersText[i].text = currentQuiz.answer[i];
            }
        }

        private void StartQuiz()
        {
            SetQuizData(0);
        }

        public void NextStepQuiz()
        {
            currentQuestion++;

            if (currentQuestion <= quizData.quiz.Length - 1)
            {
                SetQuizData(currentQuestion);
                NextQuestionButton(false);

                foreach (UIQuizColorButton item in quizColors) item.ResetColor();
            }
            else
            {
                uiButtonMainMenu.CloseBottomPanel(false);
                uiButtonMainMenu.TransitionQuizFinalPanel();
            }    
        }


        public void CheckAnswer(int numberCorrectAnswer)
        {
            if (numberCorrectAnswer == currentQuiz.numberCorrectAnswer)
            {
                ICustomizableSound.SetOnCorrectAnswer();
                point++;
                pointText.text = $" Правильных ответов: {point}";
                isCorrectAnswer = true;
            }
            else
            {
                ICustomizableSound.SetOnWrongAnswer();
                isCorrectAnswer = false;
            }

            NextQuestionButton(true);
        }

        public void NextQuestionButton(bool isActive)
        {
            if (isActive == true)
            {
                StateAnswerButton(false);
                nextQuestion.GetComponent<Button>().interactable = true;
                nextQuestion.GetComponentInChildren<Image>().sprite = activeButtonIcon;
            }
            else if (isActive == false)
            {
                StateAnswerButton(true);
                nextQuestion.GetComponent<Button>().interactable = false;
                nextQuestion.GetComponentInChildren<Image>().sprite = deactivateButtonIcon;
            }
        }

        public void StateAnswerButton(bool isActive)
        {
            if (isActive)
            {
                foreach (GameObject item in answerButton) item.GetComponent<Button>().interactable = true;
            }
            else 
            {
                foreach (GameObject item in answerButton) item.GetComponent<Button>().interactable = false;
            }
        }

        public void ResetQuiz()
        {
            point = 0;
            currentQuestion = 0;

            StateAnswerButton(true);

            foreach (UIQuizColorButton item in quizColors) item.ResetColor();

            nextQuestion.GetComponent<Button>().interactable = false;
            nextQuestion.GetComponentInChildren<Image>().sprite = deactivateButtonIcon;
        }
    }
}