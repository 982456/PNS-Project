using Application.DTO.NotificationType;
using MediatR;

namespace Application.CQRS.NotificationType.Commands
{
    public class UpdateNotificationTypeCommand : IRequest<Unit>
    {
        public required UpdateNotificationTypeDto UpdateNotificationTypeDto { get; set; }
    }
}