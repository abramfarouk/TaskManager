using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs.Tasks;

public record CreateTaskRequest(
    string Title,
    string Description,
    DateTime? DueDate,
    TaskPriority Priority
);

public record UpdateTaskStatusRequest(
    ProjectTaskStatus Status
);

public record TaskResponse(
    Guid Id,
    string Title,
    string Description,
    ProjectTaskStatus Status,
    string StatusLabel,
    DateTime? DueDate,
    TaskPriority Priority,
    string PriorityLabel,
    Guid ProjectId,
    DateTime CreatedAt
);
