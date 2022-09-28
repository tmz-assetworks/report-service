using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Entities;
using ReportService.Core.Repository;
using ReportService.Core.Response;
namespace ReportService.Application.Handlers.Subscription
{
    public class SubscriptionHandler : IRequestHandler<GetAllSubscriptionQueries, SubscriptionRPResponse>
    {
        private readonly ISubscriptionRepository _SubscriptionRPResponse;
        public SubscriptionHandler(ISubscriptionRepository subscriptionRPResponse)
        {
            _SubscriptionRPResponse = subscriptionRPResponse;
        }
       
        public async Task<SubscriptionRPResponse> Handle(GetAllSubscriptionQueries request, CancellationToken cancellationToken)
        {
            var data= await _SubscriptionRPResponse.GetMonthSubscription(request.GetallSubscriptionRequest);
            return data;
        }
    }
}
