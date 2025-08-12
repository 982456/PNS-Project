using Application.DTO.ClientApplication;
using MediatR;
using System.Collections.Generic;

namespace Application.CQRS.ClientApplication.Queries
{
    public class GetClientApplicationsListQuery : IRequest<List<ClientApplicationDto>>
    {
    }
}