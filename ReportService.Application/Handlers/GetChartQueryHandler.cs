using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Application.Handlers
{
    public class GetChartQueryHandler: IRequestHandler<GetChartQuery, ChartResult>
    {
        private readonly IChartRepository _repo;

        public GetChartQueryHandler(IChartRepository repo)
        {
            _repo = repo;
        }
        public async Task<ChartResult> Handle(GetChartQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetChartData(request.Duration);

            return new ChartResult
            {
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                Data = data.Data
            };
        }
    }
}
