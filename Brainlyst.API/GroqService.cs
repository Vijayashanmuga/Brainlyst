
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Brainlyst.API.Models;

namespace Brainlyst.API.Services
{
    public class GroqService
    {
        private readonly HttpClient _httpClient;

        public GroqService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;

            var apiKey = configuration["Groq:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Groq API key is missing."
                );
            }

            _httpClient.BaseAddress =
                new Uri("https://api.groq.com/openai/v1/");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<string> AskQuestionAsync(
            List<ChatMessageRequest> messages)
        {
            var request = new
            {
                model = "openai/gpt-oss-20b",

                messages = messages.Select(message => new
                {
                    role = message.Role,
                    content = message.Content
                }).ToList()
            };

            var response = await _httpClient.PostAsJsonAsync(
                "chat/completions",
                request
            );

            response.EnsureSuccessStatusCode();

            using var json = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync()
            );

            return json.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "No response received.";
        }
    }
}
