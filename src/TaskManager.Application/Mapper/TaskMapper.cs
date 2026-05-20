using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapper
{
    internal static class TaskMapper
    {
        internal static TaskResponse MapToResponse(ProjectTask t) => new(
            t.Id, t.Title, t.Description,
            t.Status, t.Status.ToString(),
            t.DueDate,
            t.Priority, t.Priority.ToString(),
            t.ProjectId, t.CreatedAt);
    }

}
