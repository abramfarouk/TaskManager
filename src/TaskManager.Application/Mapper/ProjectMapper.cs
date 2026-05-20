using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.DTOs.Projects;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapper
{
    internal static class ProjectMapper
    {
        internal static ProjectResponse ToResponse(Project p) =>
            new(p.Id, p.Name, p.Description, p.CreatedAt, p.Tasks?.Count ?? 0);
    }
}
