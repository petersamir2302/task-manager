using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services;

public interface IProjectService
{
    Task<List<ProjectDto>> GetUserProjects(int userId);
    Task<ProjectDetailsDto?> GetProjectById(int projectId, int userId);
    Task<ProjectDto?> CreateProject(CreateProjectRequest request, int userId);
    Task<ProjectDto?> UpdateProject(int projectId, UpdateProjectRequest request, int userId);
    Task<bool> DeleteProject(int projectId, int userId);
}

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _context;

    public ProjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectDto>> GetUserProjects(int userId)
    {
        var projects = await _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .Where(p => p.OwnerId == userId)
            .ToListAsync();

        return projects.Select(MapToProjectDto).ToList();
    }

    public async Task<ProjectDetailsDto?> GetProjectById(int projectId, int userId)
    {
        var project = await _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.AssignedToUser)
            .FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);

        if (project == null)
            return null;

        return new ProjectDetailsDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            OwnerId = project.OwnerId,
            Owner = MapToUserDto(project.Owner),
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt,
            TaskCount = project.Tasks.Count,
            Tasks = project.Tasks.Select(MapToTaskItemDto).ToList()
        };
    }

    public async Task<ProjectDto?> CreateProject(CreateProjectRequest request, int userId)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        // Reload with Owner
        await _context.Entry(project).Reference(p => p.Owner).LoadAsync();

        return MapToProjectDto(project);
    }

    public async Task<ProjectDto?> UpdateProject(int projectId, UpdateProjectRequest request, int userId)
    {
        var project = await _context.Projects
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);

        if (project == null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.Name))
            project.Name = request.Name;

        if (request.Description != null)
            project.Description = request.Description;

        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToProjectDto(project);
    }

    public async Task<bool> DeleteProject(int projectId, int userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);

        if (project == null)
            return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return true;
    }

    private static ProjectDto MapToProjectDto(Project project)
    {
        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            OwnerId = project.OwnerId,
            Owner = MapToUserDto(project.Owner),
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt,
            TaskCount = project.Tasks?.Count ?? 0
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
}


