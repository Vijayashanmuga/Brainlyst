using System.ComponentModel.DataAnnotations;

namespace Brainlyst.API.Models
{
    public class CreateConversationRequest
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";
    }
}