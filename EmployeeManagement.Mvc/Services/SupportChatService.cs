using EmployeeManagement.Mvc.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace EmployeeManagement.Mvc.Services
{
    public class SupportChatService : ISupportChatService
    {
        private readonly HttpClient _httpClient;

        public SupportChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> SendMessageAsync(string message, string sessionId)
        {
            if (_httpClient.BaseAddress is null)
            {
                return "Support chat is not configured.";
            }

            try
            {
                var payload = new ChatRequest { Message = message, SessionId = sessionId };

                var response = await _httpClient.PostAsJsonAsync("", payload);

                if (!response.IsSuccessStatusCode)
                {
                    return $"Error: n8n returned status code {(int)response.StatusCode}";
                }

                var rawJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(rawJson))
                {
                    return "Error: Received empty response from n8n.";
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<ChatResponse>(rawJson, options);

                return result?.Reply ?? rawJson;
            }
            catch (Exception ex)
            {
                return $"Error connecting to support agent: {ex.Message}";
            }
        }
    }
}