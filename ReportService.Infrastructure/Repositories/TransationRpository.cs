using ReportService.Core.Entities;
using ReportService.Core.Repository;
using ReportService.Core.Response;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Net;

namespace ReportService.Infrastructure.Repositories
{
    public class TransationRpository : OcppRepository<TransationReport>, ITransationRepository
    {
        public TransationRpository(dbContext dbContext, TokenBase token) : base(dbContext, token)
        {

        }

        async Task<TransationResponse> ITransationRepository.GetTransation(TransationRequest transationRequest)
        {
            List<TransationReport> SubscriptionReport = new List<TransationReport>();
            TransationResponse transationReponse = new TransationResponse();
            try
            {
                if (!string.IsNullOrEmpty(transationRequest.OperatorId))
                {
                    var monthlies = _dbContext.TransationReport.ToList().Where(x => x.ObjectId.ToString() == transationRequest.OperatorId).GroupBy(y =>
                                               new
                                               {
                                                   y.CreatedOn.Month,
                                                   y.CreatedOn.Year
                                               }).Select(n => new MonthlyTransation()
                                               {
                                                   MontlyPrice = n.Sum(x => x.Price),
                                                   MonthYear = n.Min(r => r.CreatedOn.ToString("MMM")) + ' ' + n.Key.Year.ToString(),
                                                   svalue = n.Min(r => r.CreatedOn.ToString("yyyyMM"))
                                               }).OrderBy(t => t.svalue).ToList();


                    var Yearlyes = _dbContext.TransationReport.ToList().Where(x => x.ObjectId.ToString() == transationRequest.OperatorId).GroupBy(y =>
                                               new
                                               {
                                                   y.CreatedOn.Year
                                               }).Select(n => new YearlyTransation()
                                               {
                                                   YearlyPrice = n.Sum(x => x.Price),
                                                   Year = n.Key.Year.ToString()
                                               }).OrderBy(t => t.Year).ToList();

                    transationReponse.data =
                        new List<AllTransation>() {
                      new AllTransation(){
                      monthlydata = monthlies,
                      yearlydata = Yearlyes,
                       }
                       };
                    if (monthlies.Count > 0 || Yearlyes.Count > 0)
                    {
                        transationReponse.StatusMessage = "record  found";
                        transationReponse.StatusCode = (int)HttpStatusCode.OK;
                    }
                    else
                    {
                        transationReponse.StatusMessage = "record not found";
                        transationReponse.StatusCode = (int)HttpStatusCode.OK;
                        transationReponse.data = null;
                    }
                }
                else
                {
                    transationReponse.StatusMessage = "record not found";
                    transationReponse.StatusCode = (int)HttpStatusCode.OK;
                    transationReponse.data = null;
                }
            }
            catch (Exception ex)
            {
                transationReponse.StatusMessage = "Please check request";
                transationReponse.StatusCode = (int)HttpStatusCode.BadRequest;
                transationReponse.data = null;

            }
            return transationReponse;
        }

        async Task<List<GetTransaction>> ITransationRepository.GetAllTransaction(AllTransactionRequest transactionRequest)
        {
            List<GetTransaction> result = new List<GetTransaction>();
            try
            {
                {
                    result = (from m in _dbContext.TransationReport
                              where (m.ObjectId == transactionRequest.OperatorId)
                              select new GetTransaction
                              {
                                  Id = m.Id,
                                  CustomerName = m.CustomerName,
                                  Price = m.Price,
                                  CreatedOn = m.CreatedOn,
                              })
                        .ToList();
                }

            }
            catch (Exception ex)
            {
            }
            return result;
        }
    }
}
