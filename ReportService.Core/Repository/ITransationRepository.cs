
using ReportService.Core.Entities;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository
{
    public interface ITransationRepository : IRepository<TransationReport>
    {
        Task<TransationResponse> GetTransation(TransationRequest transationRequest);
        Task<List<GetTransaction>> GetAllTransaction(AllTransactionRequest allTransactionRequest);
    }
}
