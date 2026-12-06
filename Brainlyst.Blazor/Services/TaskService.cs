
using Brainlyst.Blazor.Models;
using System.Collections.Generic;
using System.Linq;

namespace Brainlyst.Blazor.Services
{
    public class TaskService
    {
        private List<StudyTask> tasks = new List<StudyTask>();

        private int nextId = 1;

        // Get all tasks
        public List<StudyTask> GetTasks()
        {
            return tasks;
        }

        // Add a new task
        public void AddTask(StudyTask task)
        {
            task.Id = nextId++;

            tasks.Add(task);
        }

        // Toggle task completion
        public void ToggleTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        // Delete a task
        public void DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                tasks.Remove(task);
            }
        }
    }
}
