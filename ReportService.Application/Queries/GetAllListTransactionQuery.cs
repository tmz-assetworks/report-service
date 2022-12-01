using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetAllListTransactionQuery : IRequest<List<GetTransaction>>
    {
        public AllTransactionRequest GetAllTransactionRequest { get; set; }
        public GetAllListTransactionQuery(AllTransactionRequest allTransactionRequest)
        {
            GetAllTransactionRequest = allTransactionRequest;
        }
    }
}
