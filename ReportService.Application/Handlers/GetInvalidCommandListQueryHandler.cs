using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Application.Handlers
{
    public class GetInvalidCommandListQueryHandler:IRequestHandler<GetInvalidCommandDetailsListQuery, InvalidBootNotificationDetailResponse>
    {
        private readonly IInvalidCommandListRepository _repo;

        public GetInvalidCommandListQueryHandler(IInvalidCommandListRepository repo)
        {
            _repo = repo;
        }
        public async Task<InvalidBootNotificationDetailResponse> Handle(GetInvalidCommandDetailsListQuery request, CancellationToken cancellationToken)
        {
            var locationIds = request.LocationIds?.Select(x => (long)x).ToList() ?? new List<long>();
            var data = await _repo.GetInvalidCommandList(request.RequestType, request.Duration, locationIds, request.StartDate, request.EndDate);

            return new InvalidBootNotificationDetailResponse
            {
                StatusCode = 200,
                StatusMessage = "Success",
                Data = data.Data
            };
        }
    }
}
