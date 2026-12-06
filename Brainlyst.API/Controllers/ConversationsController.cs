
using Brainlyst.API.Data;
using Brainlyst.API.Models;
using Brainlyst.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Brainlyst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly GroqService _groqService;

        // Dependency Injection
        public ConversationsController(
            ApplicationDbContext context,
            GroqService groqService)
        {
            _context = context;
            _groqService = groqService;
        }

        // GET: api/conversations
        // Get all conversations
        [HttpGet]
        public async Task<IActionResult> GetConversations()
        {
            var conversations = await _context.ChatConversations
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(conversations);
        }

        // POST: api/conversations
        // Create a new conversation
        [HttpPost]
        public async Task<IActionResult> CreateConversation(
            [FromBody] CreateConversationRequest request)
        {
            var conversation = new ChatConversation
            {
                Title = request.Title
            };

            _context.ChatConversations.Add(conversation);

            await _context.SaveChangesAsync();

            return Created(
                $"/api/conversations/{conversation.Id}",
                new
                {
                    conversation.Id,
                    conversation.Title,
                    conversation.CreatedAt
                });
        }

        // POST: api/conversations/1/messages
        // Send a message and receive an AI response
        [HttpPost("{id:int}/messages")]
        public async Task<IActionResult> AddMessage(
            int id,
            [FromBody] CreateMessageRequest request)
        {
            // 1. Check whether conversation exists
            var conversationExists = await _context.ChatConversations
                .AnyAsync(c => c.Id == id);

            if (!conversationExists)
            {
                return NotFound("Conversation not found.");
            }

            // 2. Get previous messages
            var history = await _context.ChatMessages
                .Where(m => m.ConversationId == id)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.Id)
                .Select(m => new ChatMessageRequest
                {
                    Role = m.Role,
                    Content = m.Content
                })
                .ToListAsync();

            // 3. Add current user question
            history.Add(new ChatMessageRequest
            {
                Role = "user",
                Content = request.Content
            });

            // 4. Send history to Groq AI
            var answer = await _groqService.AskQuestionAsync(history);

            // 5. Create user message
            var userMessage = new ChatMessage
            {
                ConversationId = id,
                Role = "user",
                Content = request.Content
            };

            // 6. Create assistant message
            var assistantMessage = new ChatMessage
            {
                ConversationId = id,
                Role = "assistant",
                Content = answer
            };

            // 7. Add both messages
            _context.ChatMessages.AddRange(
                userMessage,
                assistantMessage);

            // 8. Save messages
            await _context.SaveChangesAsync();

            // 9. Return response
            return Ok(new
            {
                conversationId = id,
                userMessage,
                assistantMessage
            });
        }

        // GET: api/conversations/1/messages
        // Get messages from a specific conversation
        [HttpGet("{id:int}/messages")]
        public async Task<IActionResult> GetMessages(int id)
        {
            // 1. Check whether conversation exists
            var conversationExists = await _context.ChatConversations
                .AnyAsync(c => c.Id == id);

            if (!conversationExists)
            {
                return NotFound("Conversation not found.");
            }

            // 2. Retrieve messages
            var messages = await _context.ChatMessages
                .Where(m => m.ConversationId == id)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.Id)
                .Select(m => new
                {
                    m.Id,
                    m.ConversationId,
                    m.Role,
                    m.Content,
                    m.CreatedAt
                })
                .ToListAsync();

            return Ok(messages);
        }

        // DELETE: api/conversations/1
        // Delete a conversation and its messages
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteConversation(int id)
        {
            // 1. Find the conversation
            var conversation = await _context.ChatConversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            // 2. Check whether it exists
            if (conversation == null)
            {
                return NotFound("Conversation not found.");
            }

            // 3. Delete associated messages
            _context.ChatMessages.RemoveRange(conversation.Messages);

            // 4. Delete the conversation
            _context.ChatConversations.Remove(conversation);

            // 5. Save database changes
            await _context.SaveChangesAsync();

            // 6. Return success
            return NoContent();
        }

        // PUT: api/conversations/1
        // Rename a conversation
        [HttpPut("{id:int}")]
        public async Task<IActionResult> RenameConversation(
            int id,
            [FromBody] CreateConversationRequest request)
        {
            // 1. Find the conversation
            var conversation = await _context.ChatConversations
                .FirstOrDefaultAsync(c => c.Id == id);

            // 2. Check whether it exists
            if (conversation == null)
            {
                return NotFound("Conversation not found.");
            }

            // 3. Update title
            conversation.Title = request.Title;

            // 4. Save changes
            await _context.SaveChangesAsync();

            // 5. Return updated conversation
            return Ok(new
            {
                message = "Conversation renamed successfully.",
                conversation.Id,
                conversation.Title
            });
        }
    }
}
