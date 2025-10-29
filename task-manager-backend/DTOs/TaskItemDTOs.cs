using System.ComponentModel.DataAnnotations;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.DTOs;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    
    public DateTime? DueDate { get; set; }
    
    public int? AssignedToUserId { get; set; }
}

public class UpdateTaskRequest
{
    [MaxLength(200)]
    public string? Title { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public Models.TaskStatus? Status { get; set; }
    
    public TaskPriority? Priority { get; set; }
    
    public DateTime? DueDate { get; set; }
    
    public int? AssignedToUserId { get; set; }
}

public class TaskItemDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public Models.TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public int? AssignedToUserId { get; set; }
    public UserDto? AssignedToUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

