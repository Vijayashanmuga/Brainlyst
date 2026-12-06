
namespace Brainlyst.API.Models
{
    public class ChatConversation
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // One conversation can contain many messages
        public List<ChatMessage> Messages { get; set; } = new();
    }
}
