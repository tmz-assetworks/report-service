using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetInvalidSessionQuery : IRequest<InvalidSessionForChartResponse>
    {
        public string Duration { get; set; }
        public GetInvalidSessionQuery(string Duration)
        {
            this.Duration = Duration;
        }
    }
}
