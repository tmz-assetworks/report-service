using ReportService.Core.Entities;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Core.Repository
{
    public interface ISubscriptionRepository: IRepository<SubscriptionTransationReport>
    {
        Task<SubscriptionRPResponse> GetMonthSubscription(SubscriptionRequest subscriptionRequest);
        Task<List<GetSubscription>> GetAllSubscription(AllSubscriptionRequest allSubscriptionRequest);
    }
}
