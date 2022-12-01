using MediatR;
using ReportService.Core.Response;


namespace ReportService.Application.Queries
{
    public class GetallListSubscriptionQuery : IRequest<List<GetSubscription>>
    {
        public AllSubscriptionRequest GetallSubscriptionRequest { get; set; }
        public GetallListSubscriptionQuery(AllSubscriptionRequest allSubscriptionRequest)
        {
            GetallSubscriptionRequest = allSubscriptionRequest;
        }
    }
}
