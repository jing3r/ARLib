using System;

namespace ARLibrary
{
    public interface ICustomizableFunc
    {
        public static Action OnTakeScreenshot;
        public static Action OnStoriesSwitch;

        public static void SetOnTakeScreenshot()
        {
            OnTakeScreenshot.Invoke();
        }

        public static void SetOnStoriesSwitch()
        {
            OnStoriesSwitch.Invoke();
        }
    }
}
