using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class UIPreferensesButton : MonoBehaviour
    {
        private bool isOn = false;

        private Sprite defaultSprite;

        private void Start()
        {
            defaultSprite = this.gameObject.GetComponent<Image>().sprite;
        }

        public void ChangeColor(Sprite sprite)
        {
            if (isOn == false)
            {
                this.gameObject.GetComponent<Image>().sprite = sprite;
                isOn = true;
            }
            else
            {
                this.gameObject.GetComponent<Image>().sprite = defaultSprite;
                isOn = false;
            }
        }
    }
}