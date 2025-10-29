using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs;

public class CreateProjectRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class UpdateProjectRequest
{
    [MaxLength(200)]
    public string? Name { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int OwnerId { get; set; }
    public UserDto Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int TaskCount { get; set; }
}

public class ProjectDetailsDto : ProjectDto
{
    public List<TaskItemDto> Tasks { get; set; } = new();
}


