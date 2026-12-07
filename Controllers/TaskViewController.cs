using System.Security.Claims;
using Course_Management_System.Hubs;
using Course_Management_System.Models;
using Course_Management_System.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Course_Management_System.Controllers
{
    // Controller for managing TaskItems with real-time updates
    [Authorize]
    public class TaskViewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<TaskHub> _hubContext;

        public TaskViewController(IUnitOfWork unitOfWork, IHubContext<TaskHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }

        // GET: TaskView
        public IActionResult Index()
        {
            var tasks = _unitOfWork.TaskItems.GetAll().ToList();
            ViewBag.TotalTasks = tasks.Count;
            ViewBag.PendingTasks = tasks.Count(task => task.Status == "Pending");
            ViewBag.InProgressTasks = tasks.Count(task => task.Status == "In Progress");
            ViewBag.CompletedTasks = tasks.Count(task => task.Status == "Completed");
            ViewBag.OverdueTasks = tasks.Count(task => task.DueDateUtc < DateTime.UtcNow && task.Status != "Completed");

            return View(tasks);
        }

        // GET: TaskView/Details/5
        public IActionResult Details(int id)
        {
            var task = _unitOfWork.TaskItems.GetById(id);
            return task is null ? NotFound() : View(task);
        }

        // GET: TaskView/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new TaskItem
            {
                DueDateUtc = DateTime.UtcNow.Date.AddDays(7),
                Priority = "Medium",
                Status = "Pending"
            });
        }

        // POST: TaskView/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            ModelState.Remove(nameof(TaskItem.CreatedByEmail));
            ModelState.Remove(nameof(TaskItem.CreatedAtUtc));
            task.CreatedByEmail = CurrentUserEmail();
            task.CreatedAtUtc = DateTime.UtcNow;

            if (!ModelState.IsValid)
            {
                return View(task);
            }

            _unitOfWork.TaskItems.Add(task);
            await _unitOfWork.SaveAsync();
            await _hubContext.Clients.All.SendAsync("TaskCreated", task);

            return RedirectToAction(nameof(Index));
        }

        // GET: TaskView/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _unitOfWork.TaskItems.GetById(id);
            return task is null ? NotFound() : View(task);
        }

        // POST: TaskView/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }

            var existingTask = _unitOfWork.TaskItems.GetById(id);
            if (existingTask is null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(TaskItem.CreatedByEmail));
            ModelState.Remove(nameof(TaskItem.CreatedAtUtc));
            task.CreatedByEmail = existingTask.CreatedByEmail;
            task.CreatedAtUtc = existingTask.CreatedAtUtc;

            if (!ModelState.IsValid)
            {
                return View(task);
            }

            _unitOfWork.TaskItems.Update(task);
            await _unitOfWork.SaveAsync();
            await _hubContext.Clients.All.SendAsync("TaskUpdated", task);

            return RedirectToAction(nameof(Index));
        }

        // GET: TaskView/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var task = _unitOfWork.TaskItems.GetById(id);
            if (task is null)
            {
                return NotFound();
            }

            if (!string.Equals(task.CreatedByEmail, CurrentUserEmail(), StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            _unitOfWork.TaskItems.Delete(task);
            await _unitOfWork.SaveAsync();
            await _hubContext.Clients.All.SendAsync("TaskDeleted", id);

            return RedirectToAction(nameof(Index));
        }

        // Helper method to get the current user's email
        private string CurrentUserEmail()
        {
            return User.FindFirstValue(ClaimTypes.Email)
                ?? User.Identity?.Name
                ?? "unknown@example.com";
        }
    }
}
