using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;
using ARLibrary.ApiService;

namespace ARLibrary.ApiService
{
    /// <summary>
    /// Центральный сервис для взаимодействия с API сервера.
    /// Реализован как синглтон, который не уничтожается при смене сцен.
    /// </summary>
    public class ApiService : MonoBehaviour
    {
        public static ApiService Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private const string BaseUrl = "https://77-222-38-14.swtest.ru";
        public string ActiveUserToken { get; private set; }

        /// <summary>
        /// Отправляет запрос на вход в систему. В случае успеха сохраняет полученный токен.
        /// </summary>
        /// <returns>True в случае успешного входа, иначе false.</returns>
        public async Task<bool> LoginAsync(string email, string password)
        {
            string url = BaseUrl + "/login";
            var requestData = new LoginRequest { Email = email, Password = password };
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonConvert.DeserializeObject<LoginResponse>(request.downloadHandler.text);
                    ActiveUserToken = response.Token;
                    Debug.Log("Вход успешен. Токен получен.");
                    return true;
                }
                else
                {
                    Debug.LogError($"Ошибка входа: {request.error} | Ответ сервера: {request.downloadHandler.text}");
                    return false;
                }
            }
        }

        /// <summary>
        /// Отправляет запрос на регистрацию нового пользователя.
        /// </summary>
        public async Task<bool> RegisterUserAsync(RegistrationRequest userData)
        {
            string url = BaseUrl + "/api/registration";
            string jsonBody = JsonConvert.SerializeObject(userData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Запрос на регистрацию успешен. Проверьте почту для получения кода.");
                    return true;
                }
                else
                {
                    Debug.LogError($"Ошибка регистрации: {request.error} | Ответ: {request.downloadHandler.text}");
                    return false;
                }
            }
        }

        /// <summary>
        /// Отправляет код подтверждения email.
        /// </summary>
        public async Task<bool> ConfirmEmailAsync(string email, string code)
        {
            string url = BaseUrl + "/api/confirmationEmail";
            var requestData = new ConfirmEmailRequest { Email = email, Code = code };
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Email успешно подтвержден.");
                    return true;
                }
                else
                {
                    Debug.LogError($"Ошибка подтверждения email: {request.error} | Ответ: {request.downloadHandler.text}");
                    return false;
                }
            }
        }

        /// <summary>
        /// Запрашивает отправку 4-значного кода для смены пароля на указанный email.
        /// </summary>
        public async Task<bool> SendPasswordResetCodeAsync(string email)
        {
            string url = BaseUrl + "/api/sendEmailWithCode";
            var requestData = new SendEmailWithCodeRequest { Email = email };
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Запрос на сброс пароля успешно отправлен.");
                    return true;
                }
                else
                {
                    Debug.LogError($"Ошибка запроса кода сброса: {request.error} | Ответ: {request.downloadHandler.text}");
                    return false;
                }
            }
        }

        /// <summary>
        /// Проверяет 4-значный код сброса пароля.
        /// </summary>
        /// <returns>Временный токен для смены пароля в случае успеха, иначе null.</returns>
        public async Task<string> RevisePasswordResetCodeAsync(string email, string code)
        {
            string url = BaseUrl + "/api/reviseCode";
            var requestData = new ReviseCodeRequest { Login = email, Code = code };
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonConvert.DeserializeObject<LoginResponse>(request.downloadHandler.text);
                    Debug.Log("Код сброса пароля подтвержден. Получен временный токен.");
                    return response.Token;
                }
                else
                {
                    Debug.LogError($"Ошибка проверки кода сброса: {request.error} | Ответ: {request.downloadHandler.text}");
                    return null;
                }
            }
        }

        /// <summary>
        /// Устанавливает новый пароль, используя email и временный токен.
        /// </summary>
        public async Task<bool> ChangePasswordAsync(string email, string newPassword, string temporaryToken)
        {
            string url = BaseUrl + "/api/changePass";
            var requestData = new ChangePasswordRequest { Login = email, Password = newPassword, Token = temporaryToken };
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Пароль успешно изменен.");
                    return true;
                }
                else
                {
                    Debug.LogError($"Ошибка смены пароля: {request.error} | Ответ: {request.downloadHandler.text}");
                    return false;
                }
            }
        }

        /// <summary>
        /// Получает с сервера список всех доступных разделов/предпочтений.
        /// </summary>
        public async Task<List<Preference>> GetPreferencesAsync()
        {
            string url = BaseUrl + "/api/getPreferences";

            using (var request = UnityWebRequest.Get(url))
            {
                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonConvert.DeserializeObject<PreferenceResponse>(request.downloadHandler.text);
                    Debug.Log($"Успешно загружено {response.Preferences.Count} разделов.");
                    return response.Preferences;
                }
                else
                {
                    Debug.LogError($"Ошибка загрузки предпочтений: {request.error} | Ответ: {request.downloadHandler.text}");
                    return null;
                }
            }
        }
    }
}