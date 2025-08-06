using Newtonsoft.Json;
using System.Collections.Generic;

namespace ARLibrary
{
    [System.Serializable]
    public class UserData
    {
        public List<User> user;
    }
    
    public class User
    {
        [JsonProperty("User Name")]
        public string userName;

        [JsonProperty("Age")]
        public int userAge;

        [JsonProperty("EMail")]
        public string userEmail;

        [JsonProperty("Password")]
        public string passwordUser;
    }
}
