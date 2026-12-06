namespace Brainlyst.API.Models
{
    public class ChatRequest
    {
        public List<ChatMessageRequest> Messages { get; set; } = new();
    }

    public class ChatMessageRequest
    {
        public string Role { get; set; } = "";

        public string Content { get; set; } = "";
    }
}