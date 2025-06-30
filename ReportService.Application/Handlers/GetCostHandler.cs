using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository;
using ReportService.Core.Response;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class GetCostHandler: IRequestHandler<GetCostQuery, TransationResponse>
    {
        private readonly ITransationRepository _transationResponse;
        public GetCostHandler(ITransationRepository transationResponseResponse)
        {
            _transationResponse = transationResponseResponse;
        }

        public async Task<TransationResponse> Handle(GetCostQuery request, CancellationToken cancellationToken)
        {
            var data = await _transationResponse.GetCostData(request.GetallTransationRequest);
            return data;
        }

        
    }
}
