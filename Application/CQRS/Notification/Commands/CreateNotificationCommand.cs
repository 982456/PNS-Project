using Application.DTO.Notification;
using Application.Responses;
using MediatR;

namespace Application.CQRS.Notification.Commands
{
    public class CreateNotificationCommand : IRequest<BaseCommandResponse>
    {
        public required CreateNotificationDto CreateNotificationDto { get; set; }
    }
}