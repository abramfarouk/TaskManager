using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Mapper;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Tasks.Queries;

public record GetTasksByProjectQuery(Guid ProjectId, Guid UserId)
    : IRequest<ApiResponse<IEnumerable<TaskResponse>>>;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, ApiResponse<IEnumerable<TaskResponse>>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;

    public GetTasksByProjectQueryHandler(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<ApiResponse<IEnumerable<TaskResponse>>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.ProjectId);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to view tasks in this project.");

        var tasks = await _taskRepository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
        var responses = tasks.Select(TaskMapper.MapToResponse);

        return ApiResponse<IEnumerable<TaskResponse>>.Ok(responses);
    }
}
