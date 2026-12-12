using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Story_Spoiler.DTO
{
    internal class AuthenticationDTO
    {

        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
