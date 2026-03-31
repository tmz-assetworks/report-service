using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Application.Handlers
{
    public class GetCommandAlertQueryHandler: IRequestHandler<GetCommandAlertsQuery, AlertChartResponse>
    {
        private readonly ICommandAlertsRepository _repo;

        public GetCommandAlertQueryHandler(ICommandAlertsRepository repo)
        {
            _repo = repo;
        }
        public async Task<AlertChartResponse> Handle(GetCommandAlertsQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetCommandAlert(request.Duration);

            return new AlertChartResponse
            {
                Data = data.Data
            };
        }
    }
}
