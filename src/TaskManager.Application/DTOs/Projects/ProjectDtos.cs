namespace TaskManager.Application.DTOs.Projects;

public record CreateProjectRequest(
    string Name,
    string Description
);

public record UpdateProjectRequest(
    string Name,
    string Description
);

public record ProjectResponse(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    int TaskCount
);

public record ProjectDetailResponse(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    IEnumerable<TaskManager.Application.DTOs.Tasks.TaskResponse> Tasks
);
