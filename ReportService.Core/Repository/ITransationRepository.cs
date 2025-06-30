using ReportService.Core.Entities;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Core.Repository
{
    public interface ITransationRepository : IRepository<PaymentTransaction>
    {
        Task<TransationResponse> GetTransation(TransationRequest transationRequest);
        Task<List<GetTransaction>> GetAllTransaction(AllTransactionRequest allTransactionRequest);
        Task<TransationResponse> GetCostData(TransationRequest transationRequest);
    }
}
