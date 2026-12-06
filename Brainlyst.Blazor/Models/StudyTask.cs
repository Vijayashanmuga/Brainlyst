
namespace Brainlyst.Blazor.Models
{
    public class StudyTask
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public bool IsCompleted { get; set; }
    }
}
