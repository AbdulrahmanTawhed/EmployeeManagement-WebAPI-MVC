using System.Text.Json.Serialization;

namespace EmployeeManagement.Mvc.Models
{
    public class ChatRequest
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;

        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = null!;
    }

    public class ChatResponse
    {
        [JsonPropertyName("reply")]
        public string Reply { get; set; } = null!;
    }
}