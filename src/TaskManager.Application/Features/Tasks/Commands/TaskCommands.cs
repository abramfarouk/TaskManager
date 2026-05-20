using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Mapper;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

//  Create 

public record CreateTaskCommand(
    string Title,
    string Description,
    DateTime? DueDate,
    TaskPriority Priority,
    Guid ProjectId,
    Guid UserId) : IRequest<ApiResponse<TaskResponse>>;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, ApiResponse<TaskResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;

    public CreateTaskCommandHandler(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<ApiResponse<TaskResponse>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.ProjectId);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to add tasks to this project.");

        var task = new ProjectTask
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            ProjectId = request.ProjectId
        };

        await _taskRepository.AddAsync(task, cancellationToken);

        return ApiResponse<TaskResponse>.Created(TaskMapper.MapToResponse(task), "Task created successfully.");
    }
}

//  Update Status 

public record UpdateTaskStatusCommand(Guid TaskId, ProjectTaskStatus Status, Guid UserId)
    : IRequest<ApiResponse<TaskResponse>>;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, ApiResponse<TaskResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;

    public UpdateTaskStatusCommandHandler(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<ApiResponse<TaskResponse>> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProjectTask), request.TaskId);

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), task.ProjectId);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to update tasks in this project.");

        task.Status = request.Status;
        await _taskRepository.UpdateAsync(task, cancellationToken);

        return ApiResponse<TaskResponse>.Ok(TaskMapper.MapToResponse(task), "Task status updated.");
    }
}

//  Remove Task 

public record DeleteTaskCommand(Guid TaskId, Guid UserId) : IRequest<ApiResponse>;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, ApiResponse>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;

    public DeleteTaskCommandHandler(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<ApiResponse> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProjectTask), request.TaskId);

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), task.ProjectId);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to delete tasks in this project.");

        await _taskRepository.DeleteAsync(task, cancellationToken);

        return ApiResponse.Ok("Task deleted successfully.");
    }
}


