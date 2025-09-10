using Newtonsoft.Json;
using System.Collections.Generic;

namespace ARLibrary.ApiService
{
    // --- Модели для запросов (Request Data Transfer Objects) ---

    public class RegistrationRequest
    {
        [JsonProperty("email")] public string Email;
        [JsonProperty("password")] public string Password;
        [JsonProperty("name")] public string Name;
        [JsonProperty("age")] public int Age;
        [JsonProperty("preferences")] public List<int> Preferences;
    }

    public class LoginRequest
    {
        [JsonProperty("email")] public string Email;
        [JsonProperty("password")] public string Password;
    }

    public class ConfirmEmailRequest
    {
        [JsonProperty("email")] public string Email;
        [JsonProperty("code")] public string Code;
    }

    public class SendEmailWithCodeRequest
    {
        [JsonProperty("email")] public string Email;
    }

    public class ReviseCodeRequest
    {
        [JsonProperty("login")] public string Login; // 'login' в API используется как email
        [JsonProperty("code")] public string Code;
    }
    
    public class ChangePasswordRequest
    {
        [JsonProperty("login")] public string Login; // 'login' в API используется как email
        [JsonProperty("password")] public string Password;
        [JsonProperty("token")] public string Token;
    }
    
    // --- Модели для ответов (Response Data Transfer Objects) ---

    public class LoginResponse
    {
        [JsonProperty("token")] public string Token;
    }

    public class PreferenceResponse
    {
        [JsonProperty("preferences")] public List<Preference> Preferences;
    }
    
    public class Preference
    {
        [JsonProperty("name")] public string Name;
        [JsonProperty("photoPath")] public string PhotoPath;
        [JsonProperty("partition_id")] public int PartitionId;
    }
}