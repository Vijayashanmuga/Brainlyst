
namespace Brainlyst.Blazor.Models
{
    public class Goal
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public int TargetDays { get; set; }

        public int Progress { get; set; }

        public string Status
        {
            get
            {
                if (Progress == 0)
                    return "Not Started";

                if (Progress == 100)
                    return "Completed";

                return "In Progress";
            }
        }
    }
}
