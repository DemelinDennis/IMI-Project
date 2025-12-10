using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Imi.Project.Wpf.Core.Dtos.Base
{
    public class BaseResponseDto<T>
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
