using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class GetPaymentReportHandler : IRequestHandler<GetPaymentReportQuery, PaymentReportResponse>
    {
        private readonly IPaymentReportRepository _paymentReportRepository;

        public GetPaymentReportHandler(IPaymentReportRepository paymentReportRepository)
        {
            _paymentReportRepository = paymentReportRepository;
        }
        public Task<PaymentReportResponse> Handle(GetPaymentReportQuery request, CancellationToken cancellationToken)
        {
            return _paymentReportRepository.GetPaymentReportByMonthDuration(request.lastDurationMonth);
        }
    }
}
