using UnityEngine;
using UnityEngine.UI;

namespace ARLibrary
{
    public class UIButtonARScene : MonoBehaviour, ICustomizableFunc
    {
        public void ScreenshotButton()
        {
            ICustomizableFunc.SetOnTakeScreenshot();
        }

        public void SwitchStoryButton()
        {
            ICustomizableFunc.SetOnStoriesSwitch();
        }
    }
}
