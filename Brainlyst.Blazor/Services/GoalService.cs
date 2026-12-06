
using Brainlyst.Blazor.Models;
using System.Collections.Generic;
using System.Linq;

namespace Brainlyst.Blazor.Services
{
    public class GoalService
    {
        private List<Goal> goals = new List<Goal>();

        private int nextId = 1;

        public List<Goal> GetGoals()
        {
            return goals;
        }

        public void AddGoal(Goal goal)
        {
            goal.Id = nextId++;

            goals.Add(goal);
        }

        public void DeleteGoal(int id)
        {
            var goal = goals.FirstOrDefault(g => g.Id == id);

            if (goal != null)
            {
                goals.Remove(goal);
            }
        }
    }
}
