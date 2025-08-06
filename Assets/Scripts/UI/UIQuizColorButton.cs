using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class UIQuizColorButton : MonoBehaviour
    {
        private UIQuiz uiQuiz;

        private Image commonIcon;

        [SerializeField, Header("Иконки ответа на вопрос")]
        private Sprite correctIcon;

        [SerializeField]
        private Sprite wrongIcon;

        [SerializeField]
        private Sprite defaultIcon;

        private void Start()
        {
            uiQuiz = GetComponentInParent<UIQuiz>();

            commonIcon = GetComponent<Image>();
        }

        public void ChangeButtonColor()
        {
            if (uiQuiz.isCorrectAnswer == true)
            {
                commonIcon.sprite = correctIcon;
            }
            else
            {
                commonIcon.sprite = wrongIcon;
            } 
        }

        public void ResetColor()
        {
            commonIcon.sprite = defaultIcon;
        }
    }
}