
namespace Brainlyst.API.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int ConversationId { get; set; }

        public string Role { get; set; } = "";

        public string Content { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ChatConversation Conversation { get; set; } = null!;
    }
}
