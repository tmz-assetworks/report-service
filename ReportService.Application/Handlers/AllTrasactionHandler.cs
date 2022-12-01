using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class AllTrasactionHandler : IRequestHandler<GetAllListTransactionQuery, List<GetTransaction>>
    {
        private readonly ITransationRepository _transationResponse;
        public AllTrasactionHandler(ITransationRepository allsubscriptionRPResponse)
        {
            _transationResponse = allsubscriptionRPResponse;
        }

        public async Task<List<GetTransaction>> Handle(GetAllListTransactionQuery request, CancellationToken cancellationToken)
        {
            return await _transationResponse.GetAllTransaction(request.GetAllTransactionRequest);
        }
    }
}
