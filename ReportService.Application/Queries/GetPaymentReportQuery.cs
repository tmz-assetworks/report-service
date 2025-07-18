using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetPaymentReportQuery : IRequest<PaymentReportResponse>
    {
        public int? lastDurationMonth { get; set; }

        public GetPaymentReportQuery(int? LastDurationMonth)
        {
            lastDurationMonth = LastDurationMonth;
        }
    }
}
