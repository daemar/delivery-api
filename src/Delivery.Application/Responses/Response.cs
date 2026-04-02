using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Delivery.Application.Responses
{
    public class Response<T>
    {
        public T Data { get; set; }
        public string? Message { get; set; }

        private List<string>? _errors;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string>? Errors
        {
            get => _errors?.Count > 0 ? _errors : null; // Devuelve null si la lista está vacía. Solo se mostrar en la respuesta si es distinto de null
            set => _errors = value;
        }
    }
}
