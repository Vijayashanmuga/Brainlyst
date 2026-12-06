
using Google.GenAI;

namespace Brainlyst.API.Services
{
    public class GeminiService
    {
        private readonly Client _client;

        public GeminiService(IConfiguration configuration)
        {
            var apiKey = configuration["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Gemini API key is missing."
                );
            }

            _client = new Client(apiKey: apiKey);
        }

        public async Task<string> AskQuestionAsync(string question)
        {
            var response = await _client.Models.GenerateContentAsync(
               model: "gemini-3.8-flash",
                contents: question
            );

            return response.Candidates?[0].Content?.Parts?[0].Text
                   ?? "No response received from Gemini.";
        }
    }
}
