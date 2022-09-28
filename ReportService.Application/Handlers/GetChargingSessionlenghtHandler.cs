using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class GetChargingSessionlenghtHandler : IRequestHandler<GetAllChargingSessionLenghtQuery, ChargingSessionLenghtByLocationForChartResponse>
    {
        private readonly IChargerSessionLenghtRepository _chargerSessionLenghtRepository;

        public GetChargingSessionlenghtHandler(IChargerSessionLenghtRepository chargersessionRepository)
        {
            _chargerSessionLenghtRepository = chargersessionRepository;
        }
        

        public async Task<ChargingSessionLenghtByLocationForChartResponse> Handle(GetAllChargingSessionLenghtQuery request, CancellationToken cancellationToken)
        {
            return await _chargerSessionLenghtRepository.GetChargerSessionLenght(request.location, request.duration, request.ChargeBoxId);
        }
    }
}
