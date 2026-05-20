using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.DTOs.Projects;
using TaskManager.Application.Mapper;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Projects.Commands;



// Create Project

public record CreateProjectCommand(string Name, string Description, Guid UserId)
    : IRequest<ApiResponse<ProjectResponse>>;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ApiResponse<ProjectResponse>>
{
    private readonly IProjectRepository _projectRepository;
    public CreateProjectCommandHandler(IProjectRepository projectRepository) => _projectRepository = projectRepository;

    public async Task<ApiResponse<ProjectResponse>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new Project { Name = request.Name, Description = request.Description, UserId = request.UserId };
        await _projectRepository.AddAsync(project, cancellationToken);
        return ApiResponse<ProjectResponse>.Created(ProjectMapper.ToResponse(project), "Project created successfully.");
    }
}

// Update Project

public record UpdateProjectCommand(Guid Id, string Name, string Description, Guid UserId)
    : IRequest<ApiResponse<ProjectResponse>>;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ApiResponse<ProjectResponse>>
{
    private readonly IProjectRepository _projectRepository;
    public UpdateProjectCommandHandler(IProjectRepository projectRepository) => _projectRepository = projectRepository;

    public async Task<ApiResponse<ProjectResponse>> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to update this project.");

        project.Name = request.Name;
        project.Description = request.Description;
        await _projectRepository.UpdateAsync(project, cancellationToken);

        return ApiResponse<ProjectResponse>.Ok(ProjectMapper.ToResponse(project), "Project updated successfully.");
    }
}

// Remove Project 

public record DeleteProjectCommand(Guid Id, Guid UserId) : IRequest<ApiResponse>;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, ApiResponse>
{
    private readonly IProjectRepository _projectRepository;
    public DeleteProjectCommandHandler(IProjectRepository projectRepository) => _projectRepository = projectRepository;

    public async Task<ApiResponse> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        if (project.UserId != request.UserId)
            throw new UnauthorizedException("You are not authorized to delete this project.");

        await _projectRepository.DeleteAsync(project, cancellationToken);
        return ApiResponse.Ok("Project deleted successfully.");
    }
}
