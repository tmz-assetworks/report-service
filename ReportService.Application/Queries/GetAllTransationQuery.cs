using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetAllTransationQuery : IRequest<TransationResponse>
    {
        public TransationRequest GetallTransationRequest { get; set; }
        public GetAllTransationQuery(TransationRequest transationRequest)
        {
            GetallTransationRequest = transationRequest;
        }
    }
}
