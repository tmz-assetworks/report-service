using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Application.Handlers
{
    public class GetInvalidSessionQueryHandler:IRequestHandler<GetInvalidSessionQuery, InvalidSessionForChartResponse>
    {
        private readonly IInvalidSessionRepository _repo;

        public GetInvalidSessionQueryHandler(IInvalidSessionRepository repo)
        {
            _repo = repo;
        }

        public async Task<InvalidSessionForChartResponse> Handle(GetInvalidSessionQuery request,CancellationToken cancellationToken)
        {
            var data = await _repo.GetInvalidSessionChartData(request.Duration);

            return new InvalidSessionForChartResponse
            {
                StatusCode = 200,
                StatusMessage = "Success",
                Data = data.Data
            };
        }
    }
}
