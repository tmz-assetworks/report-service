using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Application.Handlers
{
    public class GetLocationsHandler: IRequestHandler<GetLocationsQuery, List<LocationData>>
    {
        private readonly IInvalidCommandListRepository _repo;

        public GetLocationsHandler(IInvalidCommandListRepository repository)
        {
            _repo = repository;
        }
        public async Task<List<LocationData>> Handle(GetLocationsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAllLocationName();
        }

    }
}
