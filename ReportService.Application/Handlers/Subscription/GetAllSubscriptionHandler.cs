using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers.Subscription
{
    public class GetAllSubscriptionHandler : IRequestHandler<GetallListSubscriptionQuery, List<GetSubscription>>
    {
        private readonly ISubscriptionRepository _SubscriptionRPResponse;
        public GetAllSubscriptionHandler(ISubscriptionRepository allsubscriptionRPResponse)
        {
            _SubscriptionRPResponse = allsubscriptionRPResponse;
        }

        public async Task<List<GetSubscription>> Handle(GetallListSubscriptionQuery request, CancellationToken cancellationToken)
        {
            return await _SubscriptionRPResponse.GetAllSubscription(request.GetallSubscriptionRequest);
        }
    }
}
