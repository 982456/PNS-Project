using Application.DTO.Notification;
using MediatR;
using System.Collections.Generic;
using System;

namespace Application.CQRS.Notification.Queries
{
    public class GetHighPriorityNotificationsQuery : IRequest<List<NotificationDto>>
    {
        public Guid ClientApplicationId { get; set; }
    }
}