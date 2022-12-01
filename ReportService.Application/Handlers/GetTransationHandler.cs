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
    public class GetTransationHandler : IRequestHandler<GetAllTransationQuery, TransationResponse>
    {
        private readonly ITransationRepository _transationResponse;
        public GetTransationHandler(ITransationRepository transationResponseResponse)
        {
            _transationResponse = transationResponseResponse;
        }

        public async Task<TransationResponse> Handle(GetAllTransationQuery request, CancellationToken cancellationToken)
        {
            var data = await _transationResponse.GetTransation(request.GetallTransationRequest);
            return data;
        }
    }
}
