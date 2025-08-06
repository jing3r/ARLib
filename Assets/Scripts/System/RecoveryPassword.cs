using System.Collections;
using UnityEngine;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace ARLibrary
{
    public class RecoveryPassword : MonoBehaviour
    {
        [SerializeField, Tooltip("Пароль от почты")]
        private const string emailPassword = "123";

        public void SendLink()
        { 
            
        }
    }
}