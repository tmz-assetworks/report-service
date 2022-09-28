using MediatR;
using ReportService.Core.Repositories;
using ReportService.Application.Queries;
using ReportService.Core.Entities.Charger;

namespace ReportService.Application.Handlers
{
    public class GetChargingSessionHandler : IRequestHandler<GetAllChargingSessionQuery, ChargingSessionByLocationForChartResponse>
    {
        private readonly IChargerSessionRepository _chargerSessionRepository;

        public GetChargingSessionHandler(IChargerSessionRepository chargersessionRepository)
        {
            _chargerSessionRepository = chargersessionRepository;
        }

        public async Task<ChargingSessionByLocationForChartResponse> Handle(GetAllChargingSessionQuery request, CancellationToken cancellationToken)
        {
            return await _chargerSessionRepository.GetChargerSession(request.location, request.duration, request.ChargeBoxId);
        }

    }
}
    
