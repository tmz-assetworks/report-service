using MediatR;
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
    
    public class GetEnergyByLocationIDHandler : IRequestHandler<GetEnergyByLocationIDQuery, EnergyUsedBOForChartResponse>
    {
        private readonly IEnergyByLocationIDRepository _energyByLocationIDRepository;

        public GetEnergyByLocationIDHandler(IEnergyByLocationIDRepository EnergyByLocationIDRepository)
        {
            _energyByLocationIDRepository = EnergyByLocationIDRepository;
        }

        public async Task<EnergyUsedBOForChartResponse> Handle(GetEnergyByLocationIDQuery request, CancellationToken cancellationToken)
        {
            return await _energyByLocationIDRepository.GetEnergyByLocationID(request.location, request.duration, request.chargeboxId);
        }
    }
}
