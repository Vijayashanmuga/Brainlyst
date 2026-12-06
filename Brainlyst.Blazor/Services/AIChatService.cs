
using System.Net.Http.Json;

namespace Brainlyst.Blazor.Services
{
    public class AIChatService
    {
        private readonly HttpClient _httpClient;

        public AIChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET: Get all conversations
        public async Task<List<ConversationDto>> GetConversationsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<ConversationDto>>(
                "api/conversations"
            );

            return result ?? new List<ConversationDto>();
        }

        // POST: Create a new conversation
        public async Task<ConversationDto?> CreateConversationAsync(string title)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/conversations",
                new { Title = title }
            );

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ConversationDto>();
        }

        // POST: Send a message to an existing conversation
        public async Task<SendMessageResponseDto?> SendMessageAsync(
            int conversationId,
            string content)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"api/conversations/{conversationId}/messages",
                new { Content = content }
            );

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<SendMessageResponseDto>();
        }

        // GET: Get messages from a conversation
        public async Task<List<StoredChatMessageDto>> GetMessagesAsync(
            int conversationId)
        {
            var result = await _httpClient.GetFromJsonAsync<List<StoredChatMessageDto>>(
                $"api/conversations/{conversationId}/messages"
            );

            return result ?? new List<StoredChatMessageDto>();
        }

        // DELETE: Delete a conversation
        public async Task DeleteConversationAsync(int conversationId)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/conversations/{conversationId}"
            );

            response.EnsureSuccessStatusCode();
        }

        // PUT: Rename a conversation
        public async Task RenameConversationAsync(
            int conversationId,
            string title)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/conversations/{conversationId}",
                new { Title = title }
            );

            response.EnsureSuccessStatusCode();
        }

        // DTO: Conversation
        public class ConversationDto
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
            public DateTime CreatedAt { get; set; }
        }

        // DTO: Stored chat message
        public class StoredChatMessageDto
        {
            public int Id { get; set; }
            public int ConversationId { get; set; }
            public string Role { get; set; } = "";
            public string Content { get; set; } = "";
            public DateTime CreatedAt { get; set; }
        }

        // DTO: Send message response
        public class SendMessageResponseDto
        {
            public int ConversationId { get; set; }

            public StoredChatMessageDto UserMessage { get; set; } = new();

            public StoredChatMessageDto AssistantMessage { get; set; } = new();
        }

        // Existing chat message model
        public class ChatMessage
        {
            public string Role { get; set; } = "";
            public string Content { get; set; } = "";
        }

        // AI response model
        private class AIResponse
        {
            public string Answer { get; set; } = "";
        }
    }
}
