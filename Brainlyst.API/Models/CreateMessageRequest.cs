using System.ComponentModel.DataAnnotations;

namespace Brainlyst.API.Models
{
    public class CreateMessageRequest
    {
        [Required]
        public string Content { get; set; } = "";
    }
}