using UnityEngine;

namespace ARLibrary
{
    public class AudioController : MonoBehaviour
    {
        [Space(10f),SerializeField, Header("Sound")]
        private AudioSource buttonClickSound;

        [SerializeField]
        private AudioSource correctAnswer, wrongAnswer;

        private void Start()
        {
            ICustomizableSound.onButtonClick += PlaybackButtonClickSound;
            ICustomizableSound.OnSoundCorrectAnswer += PlayCorrectAnswerSound;
            ICustomizableSound.OnSoundWrongAnswer += PlayWrongAnswerSound;
        }

        private void PlaybackButtonClickSound()
        {
            buttonClickSound.Play();
        }

        private void PlayCorrectAnswerSound()
        {
            correctAnswer.Play();
        }

        private void PlayWrongAnswerSound()
        {
            wrongAnswer.Play();
        }

        private void OnDestroy()
        {
            ICustomizableSound.onButtonClick -= PlaybackButtonClickSound;
            ICustomizableSound.OnSoundCorrectAnswer -= PlayCorrectAnswerSound;
            ICustomizableSound.OnSoundWrongAnswer -= PlayWrongAnswerSound;
        }
    }
}
