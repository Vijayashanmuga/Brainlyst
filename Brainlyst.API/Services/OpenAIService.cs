using OpenAI.Chat;

namespace Brainlyst.API.Services
{
    public class OpenAIService
    {
        private readonly ChatClient _chatClient;

        public OpenAIService(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> AskQuestionAsync(string question)
        {
            ChatCompletion completion =
                await _chatClient.CompleteChatAsync(question);

            return completion.Content[0].Text;
        }
    }
}