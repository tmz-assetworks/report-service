using MediatR;
using ReportService.Core.Entities;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetAllSubscriptionQueries: IRequest<SubscriptionRPResponse>
    {
        public SubscriptionRequest GetallSubscriptionRequest { get; set; }
        public GetAllSubscriptionQueries(SubscriptionRequest subscriptionRequest)
        {
            GetallSubscriptionRequest = subscriptionRequest;
        }
    }
}
