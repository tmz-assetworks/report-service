using MediatR;
using ReportService.Core.Repositories;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class GetUpcomingSessionByLocationIDHandler : IRequestHandler<GetUpcomingSessionsByLocationIDQuery, UpcomingSessionBOForChartResponse>
    {
        private readonly IUpcomingSessionByLocationIDRepository _UpcomingSessionByLocationIDRepository;

        public GetUpcomingSessionByLocationIDHandler(IUpcomingSessionByLocationIDRepository chargersessionRepository)
        {
            _UpcomingSessionByLocationIDRepository = chargersessionRepository;
        }

        public async Task<UpcomingSessionBOForChartResponse> Handle(GetUpcomingSessionsByLocationIDQuery request, CancellationToken cancellationToken)
        {
            return await _UpcomingSessionByLocationIDRepository.GetUpcomingSessionByLocationID(request.location, request.opratorid);
        }
    }
}
