using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetCostQuery: IRequest<TransationResponse>
    {
        public TransationRequest GetallTransationRequest { get; set; }
        public GetCostQuery(TransationRequest transationRequest)
        {
            GetallTransationRequest = transationRequest;
        }
    }
}
