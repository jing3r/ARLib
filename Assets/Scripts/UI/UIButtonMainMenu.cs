using System.Collections.Generic;
using UnityEngine;

namespace ARLibrary
{
    public class UIButtonMainMenu : MonoBehaviour, ICustomizableSound
    {
        [SerializeField]
        private List<GameObject> panel;

        [SerializeField]
        private GameObject TransitionTab;

        public void TransitionMainPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[0].Activate();
            CloseBottomPanel(true);
        }

        public void TransitionEducationObjectPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[1].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionChapterPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[2].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionSearchPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[3].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionAppLoginPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[4].Activate();
            CloseBottomPanel(true);
        }

        public void TransitionDataInputPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[5].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionQuizPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[6].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionRecoveryPasswordPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[7].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionQuizFinalPanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[8].Activate();
            CloseBottomPanel(false);
        }

        public void TransitionOneOffCodePanel()
        {
            ICustomizableSound.SetOnButtonClick();
            CloseAllPanel();

            panel[9].Activate();
            CloseBottomPanel(false);
        }

        public void OpenMobileDefaultKeyboard()
        {
            string text = string.Empty;

            TouchScreenKeyboard.Open(text, TouchScreenKeyboardType.Default);
        }

        public void OpenMobileNumberKeyboard()
        {
            string text = string.Empty;

            TouchScreenKeyboard.Open(text, TouchScreenKeyboardType.NumberPad);
        }

        private void CloseAllPanel()
        {
            foreach (GameObject obj in panel)
            {
                obj.Deactivate();
            }
        }

        public void CloseBottomPanel(bool isActive)
        {
            if (isActive == true) TransitionTab.Activate();
            if (isActive == false) TransitionTab.Deactivate();
        }
    }
}
