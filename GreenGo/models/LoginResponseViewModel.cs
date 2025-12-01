using System;
using Newtonsoft.Json;

namespace GreenGo.Models
{
    public class LoginResponseViewModel
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }
}