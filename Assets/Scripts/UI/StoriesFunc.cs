using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class StoriesFunc : MonoBehaviour, ICustomizableFunc
    {
        private EducationObjectData educationObjData => IndexStorage.instance.educationObjectData;

        [SerializeField]
        private AudioSource SampleAudioSource;

        [SerializeField]
        private Sprite onMusic, offMusic;

        [SerializeField]
        private GameObject[] speakerButton;

        private int index => IndexStorage.instance.idObject;
        public bool isOn = false;

        private void Start()
        {
            ICustomizableFunc.OnStoriesSwitch += SwitchStory;
        }

        public void SwitchStory()
        {
            if (educationObjData.educationObject[index].StoryEducation == null) return;

            foreach (var item in speakerButton)
            {
                item.GetComponent<Image>().enabled = true;
            }

            SampleAudioSource.clip = educationObjData.educationObject[index].StoryEducation;

            if (isOn == true)
            {
                SampleAudioSource.Pause();

                foreach (var item in speakerButton)
                {
                    item.GetComponent<Image>().GetComponent<Image>().sprite = offMusic;
                }

                isOn = false;
            }
            else if (isOn == false)
            {
                SampleAudioSource.Play();

                foreach (var item in speakerButton)
                {
                    item.GetComponent<Image>().GetComponent<Image>().sprite = onMusic;
                }

                isOn = true;
            }
        }

        private void OnDestroy()
        {
            ICustomizableFunc.OnStoriesSwitch -= SwitchStory;
        }
    }
}