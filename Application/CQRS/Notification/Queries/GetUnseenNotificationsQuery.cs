using Application.DTO.Notification;
using MediatR;
using System.Collections.Generic;
using System;
using Application.Contracts.IRepository;

namespace Application.CQRS.Notification.Queries
{
    public class GetUnseenNotificationsQuery : IRequest<List<NotificationDto>>
    {
        public Guid ClientApplicationId { get; set; }
    }
}