using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetCommandAlertsQuery : IRequest<AlertChartResponse>
    {
        public string Duration { get; set; }
        public GetCommandAlertsQuery(string Duration)
        {
            this.Duration = Duration;
        }
    }
}
