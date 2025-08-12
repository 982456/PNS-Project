using Application.DTO.Priority;
using MediatR;
using System.Collections.Generic;

namespace Application.CQRS.Priority.Queries
{
    public class GetPrioritiesListQuery : IRequest<List<PriorityDto>>
    {
    }
}