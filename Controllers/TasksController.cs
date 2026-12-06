using System.Security.Claims;
using Course_Management_System.Hubs;
using Course_Management_System.Models;
using Course_Management_System.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Course_Management_System.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<TaskHub> _hubContext;

        public TasksController(IUnitOfWork unitOfWork, IHubContext<TaskHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll()
        {
            return Ok(_unitOfWork.TaskItems.GetAll());
        }

        [HttpGet("{id:int}")]
        public ActionResult<TaskItem> GetById(int id)
        {
            var task = _unitOfWork.TaskItems.GetById(id);
            return task is null ? NotFound() : Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> Create(TaskItem task)
        {
            task.CreatedByEmail = CurrentUserEmail();
            task.CreatedAtUtc = DateTime.UtcNow;

            _unitOfWork.TaskItems.Add(task);
            await _unitOfWork.SaveAsync();
            await _hubContext.Clients.All.SendAsync("TaskCreated", task);

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return BadRequest("The route ID must match the task ID.");
            }

            var existingTask = _unitOfWork.TaskItems.GetById(id);
            if (existingTask is null)
            {
                return NotFound();
            }

            task.CreatedByEmail = existingTask.CreatedByEmail;
            task.CreatedAtUtc = existingTask.CreatedAtUtc;
            _unitOfWork.TaskItems.Update(task);
            await _unitOfWork.SaveAsync();
            await _hubContext.Clients.All.SendAsync("TaskUpdated", task);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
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

            return NoContent();
        }

        private string CurrentUserEmail()
        {
            return User.FindFirstValue(ClaimTypes.Email)
                ?? User.Identity?.Name
                ?? "unknown@example.com";
        }
    }
}
