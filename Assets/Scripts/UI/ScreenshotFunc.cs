using System.Collections;
using UnityEngine;

namespace ARLibrary
{
    public class ScreenshotFunc : MonoBehaviour, ICustomizableFunc
    {
        public GameObject ScreenShotButton;

        private void Start()
        {
            ICustomizableFunc.OnTakeScreenshot += TakeScreenshot;
        }

        public void TakeScreenshot()
        {
            ScreenShotButton.SetActive(false);
            StartCoroutine(Screenshot());
        }

        private IEnumerator Screenshot()
        {
            yield return new WaitForEndOfFrame();
            Texture2D texture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);

            texture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            texture.Apply();

            string name = "AR_Library" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";

            NativeGallery.SaveImageToGallery(texture, "AR Pictures", name);

            Destroy(texture);
            ScreenShotButton.SetActive(true);
        }

        private void OnDestroy()
        {
            ICustomizableFunc.OnTakeScreenshot -= TakeScreenshot;
        }
    }
}
