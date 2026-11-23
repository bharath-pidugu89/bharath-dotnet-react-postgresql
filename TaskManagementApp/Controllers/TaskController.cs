using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using TaskManagementApp.Data;
using TaskManagementApp.Models;

namespace TaskManagementApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MyTaskController : ControllerBase
    {
        private readonly TaskManagementDbContext _context;

        private readonly List<string> _priorityList = new List<string> { "Low", "Medium", "High" };

        private readonly List<string> _statusList = new List<string> { "Pending", "In Progress", "Completed" };

        public MyTaskController(TaskManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskProps>>> GetTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskProps>> GetTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            return task;
        }

        public class createPostRequest
        {
            public required string Title { get; set; }
            public string? Description { get; set; }
            public DateTime? DueDate { get; set; }
            public required string Status { get; set; }
            public required string Priority { get; set; }
        }
        [HttpPost]
        public async Task<ActionResult<TaskProps>> CreateTask(createPostRequest request)
        {
            var task = new TaskProps
            {
                Title = request.Title,
                Description = request.Description,
                DueDate = request.DueDate,
                Status = request.Status,
                Priority = request.Priority,
                CreatedAt = DateTime.UtcNow
            };

            if(!string.IsNullOrEmpty(task.Title))
            {
                return BadRequest("Title is required.");
            }

            if (!string.IsNullOrEmpty(task.Priority) && !_priorityList.Contains(task.Priority))
            {
                return BadRequest($"Invalid priority. Allowed values are: {string.Join(", ", _priorityList)}");
            }

            if(!string.IsNullOrEmpty(task.Status) && !_statusList.Contains(task.Status))
            {
                return BadRequest($"Invalid status. Allowed values are: {string.Join(", ", _statusList)}");
            }

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.ID }, task);
        }

        public class updatePutRequest
        {
            public required string Title { get; set; }
            public string? Description { get; set; }
            public DateTime? DueDate { get; set; }
            public required string Status { get; set; }
            public required string Priority { get; set; }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchTask(int id, updatePutRequest request)
        {
            var AllTrue = false;

            var existingTask = await _context.Tasks.FindAsync(id);

            if (existingTask == null)
            {
                return NotFound();
            }

            existingTask.Title = request.Title ?? existingTask.Title;
            existingTask.Description = request.Description ?? existingTask.Description;
            existingTask.DueDate = request.DueDate ?? existingTask.DueDate;

            if (!string.IsNullOrEmpty(request.Status))
            {
                if (!_statusList.Contains(request.Status))
                {
                   AllTrue = true;
                }
                existingTask.Status = request.Status;
            }

            if (!string.IsNullOrEmpty(request.Priority))
            {
                if(!_priorityList.Contains(request.Priority))
                {
                    AllTrue = true;
                }
                existingTask.Priority = request.Priority;
            }

            if (AllTrue)
            {
                return BadRequest($"Invalid status or priority. Allowed values are for Status: {string.Join(", ", _statusList)}, Priority: {string.Join(", ", _priorityList)}");
            }
            else
            {
                await _context.SaveChangesAsync();

                return NoContent();
            }
            
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}