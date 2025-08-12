using Domain.Models;
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.IRepository;

namespace Application.Contracts.IRepository
{
    public interface IApplicationNotificationTypeMapRepository : IGenericRepository<ApplicationNotificationTypeMap>
    {
        Task<ApplicationNotificationTypeMap?> GetByKeys(Guid clientApplicationId, Guid notificationTypeId, CancellationToken cancellationToken);
    }
}