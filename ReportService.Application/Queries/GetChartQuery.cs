using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetChartQuery: IRequest<ChartResult>
    {
        public string Duration { get; set; }
        public GetChartQuery(string Duration)
        {
            this.Duration = Duration;
        }
    }
}
