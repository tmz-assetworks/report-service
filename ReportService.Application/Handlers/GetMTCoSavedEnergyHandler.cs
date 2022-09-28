using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace PortalRestService.Application.Handlers.Assets.QueryHandlers
{
    public class GetMTCoSavedEnergyHandler : IRequestHandler<GetMTCoSavedEnergyQuery, List<MTCo2SavedEnergy>>
    {
        private readonly IMTCoSavedEnergyRepository mtCoSavedEnergyRepository;

        public GetMTCoSavedEnergyHandler(IMTCoSavedEnergyRepository mtCoSavedEnergyRepository)
        {
            this.mtCoSavedEnergyRepository = mtCoSavedEnergyRepository;
        }
        public async Task<List<MTCo2SavedEnergy>> Handle(GetMTCoSavedEnergyQuery request, CancellationToken cancellationToken)
        {
            return await mtCoSavedEnergyRepository.GetMTCo2SavedEnergy(request.duration, request.locations, request.operatorId);
        }
       
    }
}
    
