using Microsoft.AspNetCore.Mvc;
using TaskManagement.Business;

namespace TaskManagement.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskService _taskService;

        public HomeController()
        {
            _taskService = new TaskService();
        }

        public IActionResult Index()
        {
            var tasks = _taskService.GetTasks();
            return View(tasks);
        }

        // 3. أكمل تنفيذ إجراء DeleteTask في HomeController.cs بحيث يستدعي TaskService.DeleteTask.
        [HttpPost]
        public IActionResult DeleteTask(int id)
        {
            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }
    }
}
