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
    public class SubscriptionRepo : OcppRepository<PaymentTransaction>, ISubscriptionRepository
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
                    var monthlies = _dbContext.Users.ToList().Join (_dbContext.OperatorUserMapper, u=>u.Id,op => op.UserId, (u, op) => new {u,op}).Join(_dbContext.PaymentTransaction, opp=>opp.op.LocationId, py => py.LocationId, (opp, py) => new {opp,py}).Where(x => x.opp.u.ObjectId == subscriptionRequest.OperatorId).Where(y=>y.py.SubscriptionPlanId !=0)
                        .GroupBy(y =>
                                               new
                                               {
                                                   y.py.CreatedOn.Month,
                                                   y.py.CreatedOn.Year
                                               }).Select(n => new MonthlySubscription()
                                               {
                                                   MontlyPrice =(float)n.Sum(x => x.py.TotalAmount),
                                                   MonthYear = n.Min(r => r.py.CreatedOn.ToString("MMM")).ToString() + " " + n.Key.Year.ToString(),
                                                   svalue = n.Min(r => r.py.CreatedOn.ToString("yyyyMM"))
                                               }).OrderBy(t => t.svalue).ToList();

                    var Yearlyes = _dbContext.Users.ToList().Join(_dbContext.OperatorUserMapper, u => u.Id, op => op.UserId, (u, op) => new { u, op }).Join(_dbContext.PaymentTransaction, opp => opp.op.LocationId, py => py.LocationId, (opp, py) => new { opp, py }).Where(x => x.opp.u.ObjectId == subscriptionRequest.OperatorId).Where(y => y.py.SubscriptionPlanId != 0).GroupBy(y =>
                                               new
                                               {
                                                   y.py.CreatedOn.Year
                                               }).Select(n => new YearlySubscription()
                                               {
                                                   YearlyPrice = (float)n.Sum(x => x.py.TotalAmount),
                                                   Year = n.Key.Year.ToString()
                                               }).OrderBy(t => t.Year).ToList();

                var subscriptiontype = _dbContext.Users.ToList().Where(x => x.ObjectId == subscriptionRequest.OperatorId).Join(_dbContext.OperatorUserMapper, u => u.Id, op => op.UserId, (u, op) => new { u, op }).Join(_dbContext.PaymentTransaction, opp => opp.op.LocationId, py => py.LocationId, (opp, py) => new { opp, py }).Join(_dbContext.SubscriptionPlan, spop=> spop.py.SubscriptionPlanId, sp => sp.Id, (spop, sp) => new {spop,sp})
                    .GroupBy(y =>
                                               new
                                               {
                                                   y.sp.SubscriptionPlanName
                                               }).Select(n => new SubscriptionType()
                                               {
                                                   SubPrice = (float)n.Sum(x => x.spop.py.TotalAmount),
                                                   SubType = n.Key.SubscriptionPlanName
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
            List<GetSubscription> result=new List<GetSubscription>();
            AllSubscriptionResponse subscriptionrepo = new AllSubscriptionResponse();
            try
            {
                if (!string.IsNullOrEmpty(subscriptionRequest.fromdate) || !string.IsNullOrEmpty(subscriptionRequest.todate))
                {
                    if (!string.IsNullOrEmpty(subscriptionRequest.fromdate) && !string.IsNullOrEmpty(subscriptionRequest.todate))
                    {
                        subscriptionRequest.fromdate = Convert.ToDateTime(subscriptionRequest.fromdate).ToString("yyyy-MM-dd");
                        subscriptionRequest.todate = Convert.ToDateTime(subscriptionRequest.todate).ToString("yyyy-MM-dd");
                        result = (from u in _dbContext.Users.Where(u => u.ObjectId == subscriptionRequest.OperatorId)
                                  join o in _dbContext.OperatorUserMapper on u.Id equals o.UserId
                                  join p in _dbContext.PaymentTransaction on o.LocationId equals p.LocationId
                                  join s in _dbContext.SubscriptionPlan on p.SubscriptionPlanId equals s.Id
                                  join l in _dbContext.Locations on p.LocationId equals l.Id
                                  select new GetSubscription
                                  {
                                      Id = p.Id,
                                      SubscriptionPlan = s.SubscriptionPlanName,
                                      TotalAmount = p.TotalAmount,
                                      Remark = p.Remark,
                                      CreatedOn = p.CreatedOn,
                                      LocationName = l.LocationName,
                                      VIN = p.VIN,
                                      RFID = p.RFID,
                                      SalesTax = p.SalesTax,
                                      TransactionFee = p.TransactionFee,
                                      Tax = p.Tax,
                                      GracePeriod = p.GracePeriod,
                                      ConsumedEnergy = p.ConsumedEnergy,
                                      ConsumedTime = p.ConsumedTime,
                                      PaymentStatus = p.PaymentStatus,
                                      ModifiedOn = p.ModifiedOn,
                                  }).ToList<GetSubscription>();
                        result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;
                        if (result != null)
                        {
                            if (!string.IsNullOrEmpty(subscriptionRequest.fromdate))
                            {
                                result = result.Where(o => Convert.ToDateTime(o.CreatedOn) >= Convert.ToDateTime(subscriptionRequest.fromdate) && Convert.ToDateTime(o.CreatedOn) <= Convert.ToDateTime(subscriptionRequest.todate)).ToList();
                            }
                        }
                    }
                }
                else
                {
                    result = (from u in _dbContext.Users.Where(u => u.ObjectId == subscriptionRequest.OperatorId)
                              join o in _dbContext.OperatorUserMapper on u.Id equals o.UserId
                              join p in _dbContext.PaymentTransaction on o.LocationId equals p.LocationId
                              join s in _dbContext.SubscriptionPlan on p.SubscriptionPlanId equals s.Id
                              join l in _dbContext.Locations on p.LocationId equals l.Id
                              select new GetSubscription
                              {
                                  Id = p.Id,
                                  SubscriptionPlan = s.SubscriptionPlanName,
                                  TotalAmount = p.TotalAmount,
                                  Remark = p.Remark,
                                  CreatedOn = p.CreatedOn,
                                  LocationName = l.LocationName,
                                  VIN = p.VIN,
                                  RFID = p.RFID,
                                  SalesTax = p.SalesTax,
                                  TransactionFee = p.TransactionFee,
                                  Tax = p.Tax,
                                  GracePeriod = p.GracePeriod,
                                  ConsumedEnergy = p.ConsumedEnergy,
                                  ConsumedTime = p.ConsumedTime,
                                  PaymentStatus = p.PaymentStatus,
                                  ModifiedOn = p.ModifiedOn,
                              }).ToList<GetSubscription>();
                    result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;

                }

            }
            catch(Exception ex)
            {
            }
            return result;
        }
    }
}
