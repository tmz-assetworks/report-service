using Nest;
using ReportService.Core.Entities;
using ReportService.Core.PagingHelper;
using ReportService.Core.Repository;
using ReportService.Core.Response;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Linq;
using System.Net;

namespace ReportService.Infrastructure.Repositories
{
    public class SubscriptionRepo : OcppRepository<SubscriptionTransationReport>, ISubscriptionRepository
    {
        public SubscriptionRepo(dbContext dbContext,TokenBase token) : base(dbContext,token)
        {

        }

        async Task<SubscriptionRPResponse> ISubscriptionRepository.GetMonthSubscription(SubscriptionRequest subscriptionRequest)
        {
            List<SubscriptionTransationReport> SubscriptionReport = new List<SubscriptionTransationReport>();
            SubscriptionRPResponse subscriptionRPResponse = new SubscriptionRPResponse();
            try
            {
                if (!string.IsNullOrEmpty(subscriptionRequest.OperatorId))
                {
                    var monthlies = _dbContext.SubscriptionTransationReport.ToList().Where(x => x.CustomerId.ToString() == subscriptionRequest.OperatorId).GroupBy(y =>
                                               new
                                               {
                                                   y.CreatedOn.Month,
                                                   y.CreatedOn.Year
                                               }).Select(n => new MonthlySubscription()
                                               {
                                                   MontlyPrice = n.Sum(x => x.Price),
                                                   MonthYear = n.Min(r => r.CreatedOn.ToString("MMM")) + ' ' + n.Key.Year.ToString(),
                                                   svalue = n.Min(r => r.CreatedOn.ToString("yyyyMM"))
                                               }).OrderBy(t => t.svalue).ToList();


                    var Yearlyes = _dbContext.SubscriptionTransationReport.ToList().Where(x => x.CustomerId.ToString() == subscriptionRequest.OperatorId).GroupBy(y =>
                                               new
                                               {
                                                   y.CreatedOn.Year
                                               }).Select(n => new YearlySubscription()
                                               {
                                                   YearlyPrice = n.Sum(x => x.Price),
                                                   Year = n.Key.Year.ToString()
                                               }).OrderBy(t => t.Year).ToList();

                    var subscriptiontype = _dbContext.SubscriptionTransationReport.ToList().Where(x => x.CustomerId.ToString() == subscriptionRequest.OperatorId).GroupBy(y =>
                                               new
                                               {
                                                   y.PricingPlanName
                                               }).Select(n => new SubscriptionType()
                                               {
                                                   SubPrice = n.Sum(x => x.Price),
                                                   SubType = n.Key.PricingPlanName
                                               }).ToList();
                    
                    subscriptionRPResponse.data =
                        new List<Alldata>() {
                      new Alldata(){
                      monthlydata = monthlies,
                      yearlydata = Yearlyes,
                      datatype=subscriptiontype,
                       }
                       };
                    if(monthlies.Count>0 || Yearlyes.Count>0 || subscriptiontype.Count>0)
                    {
                        subscriptionRPResponse.StatusMessage = "record  found";
                        subscriptionRPResponse.StatusCode = (int)HttpStatusCode.OK;
                    }
                    else
                    {
                        subscriptionRPResponse.StatusMessage = "record not found";
                        subscriptionRPResponse.StatusCode = (int)HttpStatusCode.OK;
                        subscriptionRPResponse.data = null;
                    }
                }
                else
                {
                    subscriptionRPResponse.StatusMessage = "record not found";
                    subscriptionRPResponse.StatusCode = (int)HttpStatusCode.OK;
                    subscriptionRPResponse.data = null;
                }
            }
            catch(Exception ex)
            {
                subscriptionRPResponse.StatusMessage = "Please check request";
                subscriptionRPResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                subscriptionRPResponse.data = null;

            }
            return subscriptionRPResponse;
        }
        async Task<List<GetSubscription>> ISubscriptionRepository.GetAllSubscription(AllSubscriptionRequest subscriptionRequest)
        {
            List<GetSubscription> result = new List<GetSubscription>();
            try
            {
                    {
                        result = (from m in _dbContext.SubscriptionTransationReport
                                  where (m.CustomerId == subscriptionRequest.OperatorId)
                                  select new GetSubscription
                                  {
                                      Id = m.Id,
                                      CustomerName = m.CustomerName,
                                      PricingPlanName = m.PricingPlanName,
                                      Price = m.Price,
                                      CreatedOn = m.CreatedOn,
                                  })
                            .ToList();
                    }
                    
            }
            catch(Exception ex)
            {
            }
            return result;
        }
    }
}
