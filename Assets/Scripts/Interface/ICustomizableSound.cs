using System;

namespace ARLibrary
{
    public interface ICustomizableSound
    {
        public static event Action onButtonClick;
        public static event Action OnSoundCorrectAnswer;
        public static event Action OnSoundWrongAnswer;

        public static void SetOnButtonClick()
        {
            onButtonClick.Invoke();
        }

        public static void SetOnCorrectAnswer()
        {
            OnSoundCorrectAnswer.Invoke();
        }

        public static void SetOnWrongAnswer()
        {
            OnSoundWrongAnswer.Invoke();
        }
    }
}
