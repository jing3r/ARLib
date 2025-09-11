using Newtonsoft.Json;
using System.Collections.Generic;

namespace ARLibrary.ApiService
{
    #region Request DTOs
    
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
        [JsonProperty("login")] public string Login; // В API 'login' используется как email
        [JsonProperty("code")] public string Code;
    }

    public class ChangePasswordRequest
    {
        [JsonProperty("login")] public string Login; // В API 'login' используется как email
        [JsonProperty("password")] public string Password;
        [JsonProperty("token")] public string Token;
    }
    
    public class SavePreferencesRequest
    {
        [JsonProperty("token")] public string Token;
        [JsonProperty("preferences")] public List<int> Preferences;
    }

    #endregion

    #region Response DTOs

    public class LoginResponse
    {
        [JsonProperty("token")] public string Token;
    }
    
    public class PreferenceResponse
    {
        [JsonProperty("preferences")] public List<Preference> Preferences;
    }
    
    public class RecommendationResponse
    {
        [JsonProperty("recommendation")]
        public List<RecommendationPartition> Recommendation { get; set; }
    }
    
    #endregion
    
    #region Data Models

    public class Preference
    {
        [JsonProperty("name")] public string Name;
        [JsonProperty("photoPath")] public string PhotoPath;
        [JsonProperty("partition_id")] public int PartitionId;
    }
    
    public class RecommendationPartition
    {
        [JsonProperty("partitionId")] public int PartitionId { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("models")] public List<Model> Models { get; set; }
    }
    
    public class Model
    {
        [JsonProperty("model_id")] public int Id;
        [JsonProperty("model_name")] public string Name;
        [JsonProperty("description")] public string Description;
        [JsonProperty("icon_url")] public string ImagePath;
        [JsonProperty("model_path")] public string PrefabName; // Имя префаба в Resources
        [JsonProperty("animation")] public bool HasAnimation;
        [JsonProperty("test")] public bool HasTest;
        [JsonProperty("liked")] public bool IsLiked;
        [JsonProperty("childModelDtoList")] public List<Model> ChildModels;
    }
    
    #endregion
}