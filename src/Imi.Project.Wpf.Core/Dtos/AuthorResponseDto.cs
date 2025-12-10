using Imi.Project.Wpf.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Imi.Project.Wpf.Core.Dtos
{
    public class AuthorResponseDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("firstname")]
        public string FirstName { get; set; }

        [JsonPropertyName("nationality")]
        public int Nationality { get; set; }

        [JsonPropertyName("sex")]
        public int Sex { get; set; }
    }
}
