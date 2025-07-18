using MediatR;
using ReportService.Application.Queries;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repositories;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Handlers
{
    public class GetAvialableChargerHandler : IRequestHandler<GetAvialableChargerQuery, AvialableChargerResponse>
    {
        private readonly IAvialableChargerRepository _avialableChargerRepository;

        public GetAvialableChargerHandler(IAvialableChargerRepository chargersessionRepository)
        {
            _avialableChargerRepository = chargersessionRepository;
        }
        public Task<AvialableChargerResponse> Handle(GetAvialableChargerQuery request, CancellationToken cancellationToken)
        {
            return _avialableChargerRepository.GetAvialableChargerByMonthDuration(request.lastDurationMonth);
        }
    }
}
