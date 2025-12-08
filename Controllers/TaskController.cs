using future.Dto;
using future.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace future.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService) {

            _taskService = taskService;
        }

        [HttpPost("create")]
        public IActionResult CreateTask( [FromBody] CreateTaskDto createTask)
        {
            var createTasks = _taskService.Create(createTask);

            
            return Ok(createTasks);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllTasks([FromQuery] int? status, [FromQuery] int? priority, [FromQuery] string? search)
        {
       var tasks = _taskService.GetAll(status, priority,search);
    return Ok(tasks);
        }

        [HttpGet]
        [Route("manager")]
        [Authorize(Roles = "Manager")]

        public IActionResult GetManagerTasks([FromQuery] int orgId, [FromQuery] int? status = null, [FromQuery] int? priority = null, [FromQuery] string? search = null)
        {
            var tasks = _taskService.GetManagerTasks(orgId, status, priority, search);
     return Ok(tasks);
        }


        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null)
                return NotFound("Task not found");

            return Ok(task);
        }
    }
}
