using Application.DTO.Priority;
using MediatR;

namespace Application.CQRS.Priority.Commands
{
    public class UpdatePriorityCommand : IRequest<Unit>
    {
        public required UpdatePriorityDto UpdatePriorityDto { get; set; }
    }
}