using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers;

[ApiController]
[Route("api/projects/{projectId}/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim!.Value);
    }

    /// <summary>
    /// Get all tasks for a project
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TaskItemDto>>> GetTasks(int projectId)
    {
        try
        {
            var userId = GetUserId();
            var tasks = await _taskService.GetProjectTasks(projectId, userId);
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks");
            return StatusCode(500, new { error = "Failed to retrieve tasks" });
        }
    }

    /// <summary>
    /// Get a specific task
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItemDto>> GetTask(int projectId, int id)
    {
        try
        {
            var userId = GetUserId();
            var task = await _taskService.GetTaskById(id, userId);
            
            if (task == null || task.ProjectId != projectId)
            {
                return NotFound(new { error = "Task not found" });
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving task");
            return StatusCode(500, new { error = "Failed to retrieve task" });
        }
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> CreateTask(int projectId, [FromBody] CreateTaskRequest request)
    {
        try
        {
            var userId = GetUserId();
            var task = await _taskService.CreateTask(projectId, request, userId);
            
            if (task == null)
            {
                return BadRequest(new { error = "Failed to create task. Project may not exist." });
            }

            return CreatedAtAction(nameof(GetTask), new { projectId, id = task.Id }, task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            return StatusCode(500, new { error = "Failed to create task" });
        }
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskItemDto>> UpdateTask(int projectId, int id, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var userId = GetUserId();
            var task = await _taskService.UpdateTask(id, request, userId);
            
            if (task == null || task.ProjectId != projectId)
            {
                return NotFound(new { error = "Task not found" });
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating task");
            return StatusCode(500, new { error = "Failed to update task" });
        }
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(int projectId, int id)
    {
        try
        {
            var userId = GetUserId();
            var success = await _taskService.DeleteTask(id, userId);
            
            if (!success)
            {
                return NotFound(new { error = "Task not found" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting task");
            return StatusCode(500, new { error = "Failed to delete task" });
        }
    }
}


