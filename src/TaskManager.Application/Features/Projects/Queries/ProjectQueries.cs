using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.DTOs.Projects;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Projects.Queries;

// Get All 

public record GetAllProjectsQuery(Guid UserId) : IRequest<ApiResponse<IEnumerable<ProjectResponse>>>;

public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, ApiResponse<IEnumerable<ProjectResponse>>>
{
    private readonly IProjectRepository _projectRepository;

    public GetAllProjectsQueryHandler(IProjectRepository projectRepository) =>
        _projectRepository = projectRepository;

    public async Task<ApiResponse<IEnumerable<ProjectResponse>>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        var responses = projects.Select(p => new ProjectResponse(p.Id, p.Name, p.Description, p.CreatedAt, p.Tasks?.Count ?? 0));
        return ApiResponse<IEnumerable<ProjectResponse>>.Ok(responses);
    }
}

// Get By Id 

public record GetProjectByIdQuery(Guid Id, Guid UserId) : IRequest<ApiResponse<ProjectDetailResponse>>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ApiResponse<ProjectDetailResponse>>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectByIdQueryHandler(IProjectRepository projectRepository) =>
        _projectRepository = projectRepository;

    public async Task<ApiResponse<ProjectDetailResponse>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdWithTasksAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to view this project.");

        var taskResponses = project.Tasks.Select(MapTask);
        var response = new ProjectDetailResponse(project.Id, project.Name, project.Description, project.CreatedAt, taskResponses);

        return ApiResponse<ProjectDetailResponse>.Ok(response);
    }

    private static TaskResponse MapTask(ProjectTask t) => new(
        t.Id, t.Title, t.Description,
        t.Status, t.Status.ToString(),
        t.DueDate,
        t.Priority, t.Priority.ToString(),
        t.ProjectId, t.CreatedAt);
}
