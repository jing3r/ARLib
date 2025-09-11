using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

namespace ARLibrary.ApiService
{
    /// <summary>
    /// Центральный сервис для всего взаимодействия с API сервера.
    /// Реализован как синглтон, который не уничтожается при смене сцен.
    /// </summary>
    public class ApiService : MonoBehaviour
    {
        #region Singleton & Core Properties
        
        private static ApiService _instance;
        public static ApiService Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("ApiService");
                    _instance = go.AddComponent<ApiService>();
                }
                return _instance;
            }
        }
        
        private const string BaseUrl = "https://77-222-38-14.swtest.ru";
        public string ActiveUserToken { get; private set; }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        #endregion

        #region User Authentication & Management

        public async Task<bool> LoginAsync(string email, string password)
        {
            var requestData = new LoginRequest { Email = email, Password = password };
            var response = await SendPostRequestAsync<LoginResponse>("/login", requestData);
            
            if (response != null)
            {
                ActiveUserToken = response.Token;
                return !string.IsNullOrEmpty(ActiveUserToken);
            }
            return false;
        }

        public Task<bool> RegisterUserAsync(RegistrationRequest userData)
        {
            return SendPostRequestAsync("/api/registration", userData);
        }

        public Task<bool> ConfirmEmailAsync(string email, string code)
        {
            var requestData = new ConfirmEmailRequest { Email = email, Code = code };
            return SendPostRequestAsync("/api/confirmationEmail", requestData);
        }

        public Task<bool> SendPasswordResetCodeAsync(string email)
        {
            var requestData = new SendEmailWithCodeRequest { Email = email };
            return SendPostRequestAsync("/api/sendEmailWithCode", requestData);
        }
        
        public Task<LoginResponse> RevisePasswordResetCodeAsync(string email, string code)
        {
            var requestData = new ReviseCodeRequest { Login = email, Code = code };
            return SendPostRequestAsync<LoginResponse>("/api/reviseCode", requestData);
        }
        
        public Task<bool> ChangePasswordAsync(string email, string newPassword, string temporaryToken)
        {
            var requestData = new ChangePasswordRequest { Login = email, Password = newPassword, Token = temporaryToken };
            return SendPostRequestAsync("/api/changePass", requestData);
        }

        public Task<bool> SavePreferencesAsync(List<int> preferenceIds)
        {
            if (string.IsNullOrEmpty(ActiveUserToken))
            {
                Debug.LogWarning("Попытка сохранить предпочтения без активного токена.");
                return Task.FromResult(false);
            }
            var requestData = new SavePreferencesRequest { Token = ActiveUserToken, Preferences = preferenceIds };
            return SendPostRequestAsync("/savePreferences", requestData);
        }

        #endregion

        #region Content Fetching

        public async Task<List<Preference>> GetPreferencesAsync()
        {
            var response = await SendGetRequestAsync<PreferenceResponse>("/api/getPreferences");
            return response?.Preferences;
        }
        
        public void GetAllModels(System.Action<List<Model>> onSuccess, System.Action<string> onError)
        {
            StartCoroutine(SendGetRequestCoroutine<RecommendationResponse>("/api/model/getAllModels", 
                (response) => {
                    List<Model> allModels = response?.Recommendation?
                        .SelectMany(p => p.Models ?? new List<Model>())
                        .ToList() ?? new List<Model>();
                    onSuccess?.Invoke(allModels);
                }, onError));
        }

        public void GetModelsByPartition(List<int> partitionIds, System.Action<List<Model>> onSuccess, System.Action<string> onError)
        {
            var requestData = new { partitions = partitionIds };
            StartCoroutine(SendPostRequestCoroutine<RecommendationResponse>("/api/getRecomendation", requestData,
                (response) => {
                    List<Model> models = response?.Recommendation?
                        .SelectMany(p => p.Models ?? new List<Model>())
                        .ToList() ?? new List<Model>();
                    onSuccess?.Invoke(models);
                }, onError));
        }
        
        #endregion

        #region Private Web Request Helpers
        
        // --- Асинхронные хелперы (для async/await) ---
        
        private async Task<TResponse> SendPostRequestAsync<TResponse>(string endpoint, object requestData) where TResponse : class
        {
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(BaseUrl + endpoint, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    return JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text);
                }
                Debug.LogError($"API Error on {endpoint}: {request.error} | Response: {request.downloadHandler.text}");
                return null;
            }
        }

        private async Task<bool> SendPostRequestAsync(string endpoint, object requestData)
        {
            // Перегрузка для запросов, которые не возвращают полезного тела, только статус успеха.
            return await SendPostRequestAsync<object>(endpoint, requestData) != null;
        }
        
        private async Task<TResponse> SendGetRequestAsync<TResponse>(string endpoint) where TResponse : class
        {
            using (var request = UnityWebRequest.Get(BaseUrl + endpoint))
            {
                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    return JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text);
                }
                Debug.LogError($"API Error on {endpoint}: {request.error} | Response: {request.downloadHandler.text}");
                return null;
            }
        }
        
        // --- Хелперы на корутинах (для коллбэков) ---

        private IEnumerator SendPostRequestCoroutine<TResponse>(string endpoint, object requestData, System.Action<TResponse> onSuccess, System.Action<string> onError)
        {
            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (var request = new UnityWebRequest(BaseUrl + endpoint, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    try { onSuccess?.Invoke(JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text)); }
                    catch (System.Exception e) { onError?.Invoke($"Ошибка десериализации: {e.Message}"); }
                }
                else { onError?.Invoke($"Ошибка сети: {request.error}"); }
            }
        }
        
        private IEnumerator SendGetRequestCoroutine<TResponse>(string endpoint, System.Action<TResponse> onSuccess, System.Action<string> onError)
        {
            using (var request = UnityWebRequest.Get(BaseUrl + endpoint))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    try { onSuccess?.Invoke(JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text)); }
                    catch (System.Exception e) { onError?.Invoke($"Ошибка десериализации: {e.Message}"); }
                }
                else { onError?.Invoke($"Ошибка сети: {request.error}"); }
            }
        }

        #endregion
    }
}