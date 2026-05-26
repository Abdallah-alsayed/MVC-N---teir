using System.Collections.Generic;
using System.Linq;

namespace TaskManagement.DataAccess
{
    public class TaskRepository
    {
        private static List<Task> _tasks = new List<Task>
        {
            new Task { Id = 1, Title = "Task 1", Description = "Initial Task 1", IsCompleted = false },
            new Task { Id = 2, Title = "Task 2", Description = "Initial Task 2", IsCompleted = true }
        };

        public List<Task> GetAll()
        {
            return _tasks;
        }

        public Task GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void Add(Task task)
        {
            task.Id = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
            _tasks.Add(task);
        }

        // 1. أكمل تنفيذ ميزة حذف المهمة في TaskRepository.cs عند الأماكن التي تحتوي على TODO.
        public void Delete(int id)
        {
            var task = GetById(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }
    }
}
