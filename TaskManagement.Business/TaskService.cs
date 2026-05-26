using System.Collections.Generic;
using TaskManagement.DataAccess;

namespace TaskManagement.Business
{
    public class TaskService
    {
        private readonly TaskRepository _repository;

        public TaskService()
        {
            _repository = new TaskRepository();
        }

        public List<TaskManagement.DataAccess.Task> GetTasks()
        {
            return _repository.GetAll();
        }

        // 2. أكمل ربط حذف المهمة في TaskService.cs بحيث يستدعي الدالة الصحيحة من طبقة DataAccess.
        public void DeleteTask(int id)
        {
            _repository.Delete(id);
        }
    }
}
