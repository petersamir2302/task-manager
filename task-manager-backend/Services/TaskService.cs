using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services;

public interface ITaskService
{
    Task<List<TaskItemDto>> GetProjectTasks(int projectId, int userId);
    Task<TaskItemDto?> GetTaskById(int taskId, int userId);
    Task<TaskItemDto?> CreateTask(int projectId, CreateTaskRequest request, int userId);
    Task<TaskItemDto?> UpdateTask(int taskId, UpdateTaskRequest request, int userId);
    Task<bool> DeleteTask(int taskId, int userId);
}

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItemDto>> GetProjectTasks(int projectId, int userId)
    {
        // Verify project ownership
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == projectId && p.OwnerId == userId);

        if (!projectExists)
            return new List<TaskItemDto>();

        var tasks = await _context.Tasks
            .Include(t => t.AssignedToUser)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return tasks.Select(MapToTaskItemDto).ToList();
    }

    public async Task<TaskItemDto?> GetTaskById(int taskId, int userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.AssignedToUser)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.OwnerId == userId);

        return task == null ? null : MapToTaskItemDto(task);
    }

    public async Task<TaskItemDto?> CreateTask(int projectId, CreateTaskRequest request, int userId)
    {
        // Verify project ownership
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);

        if (project == null)
            return null;

        // Validate assigned user if provided
        if (request.AssignedToUserId.HasValue)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.AssignedToUserId.Value);
            if (!userExists)
                return null;
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            ProjectId = projectId,
            AssignedToUserId = request.AssignedToUserId,
            Status = Models.TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        await _context.Entry(task).Reference(t => t.AssignedToUser).LoadAsync();

        return MapToTaskItemDto(task);
    }

    public async Task<TaskItemDto?> UpdateTask(int taskId, UpdateTaskRequest request, int userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.AssignedToUser)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.OwnerId == userId);

        if (task == null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.Title))
            task.Title = request.Title;

        if (request.Description != null)
            task.Description = request.Description;

        if (request.Status.HasValue)
            task.Status = request.Status.Value;

        if (request.Priority.HasValue)
            task.Priority = request.Priority.Value;

        if (request.DueDate.HasValue)
            task.DueDate = request.DueDate.Value;

        if (request.AssignedToUserId.HasValue)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.AssignedToUserId.Value);
            if (userExists)
                task.AssignedToUserId = request.AssignedToUserId.Value;
        }

        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Reload assigned user if changed
        await _context.Entry(task).Reference(t => t.AssignedToUser).LoadAsync();

        return MapToTaskItemDto(task);
    }

    public async Task<bool> DeleteTask(int taskId, int userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.OwnerId == userId);

        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }

    private static TaskItemDto MapToTaskItemDto(TaskItem task)
    {
        return new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUser = task.AssignedToUser != null ? MapToUserDto(task.AssignedToUser) : null,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        };
    }
}

