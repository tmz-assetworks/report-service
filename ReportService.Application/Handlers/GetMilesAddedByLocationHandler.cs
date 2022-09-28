using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ReportService.Core.Response.MilesAddedByLocation;

namespace ReportService.Application.Handlers
{
    public class GetMilesAddedByLocationHandler : IRequestHandler<GetMilesAddedByLocationQuery, MilesAddedByLocationChartResponse>
    {
        private readonly IMilesAddedByLocationQueryRepository _MilesAddedByLocationRepository;

        public GetMilesAddedByLocationHandler(IMilesAddedByLocationQueryRepository MilesAddedByLocationRepository)
        {
            _MilesAddedByLocationRepository = MilesAddedByLocationRepository;
        }

        public async Task<MilesAddedByLocationChartResponse> Handle(GetMilesAddedByLocationQuery request, CancellationToken cancellationToken)
        {
            return await _MilesAddedByLocationRepository.GetMilesAddedByLocation(request.location, request.duration, request.chargeBoxId);
        }
    }
}
