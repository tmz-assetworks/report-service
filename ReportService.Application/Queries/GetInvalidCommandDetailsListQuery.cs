using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetInvalidCommandDetailsListQuery: IRequest<InvalidBootNotificationDetailResponse>
    {
        public string? RequestType { get; set; }
        public string? Duration { get; set; }
        public List<int>? LocationIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public GetInvalidCommandDetailsListQuery(string? RequestType,string? Duration, List<int>? LocationIds, DateTime? StartDate, DateTime? EndDate)
        {
            this.RequestType=RequestType;
            this.Duration = Duration;
            this.LocationIds=LocationIds;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
        }
    }
}
