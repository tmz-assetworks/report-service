using Microsoft.EntityFrameworkCore;
using Nest;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.Repositories
{
    public class PaymentReportRepository : OcppRepository<PaymentReportResponse>, IPaymentReportRepository
    {
        public PaymentReportRepository(Infrastructure.DBContext.dbContext dbContext, Helper.TokenBase token) : base(dbContext, token)
        {
        }
        public async Task<PaymentReportResponse> GetPaymentReportByMonthDuration(int? lastDurationMonth)
        {
            PaymentReportResponse obj = new PaymentReportResponse();
            try
            {
                var lastNMonths = 0;
                if (lastDurationMonth != null)
                {
                    lastNMonths = (int)lastDurationMonth;
                }
                DateTime startDate;
                DateTime endDate;
                var today = DateTime.Today;
                List<DateTime> monthRange;

                if (lastNMonths > 0)
                {
                    // Case: lastDurationMonth > 0 → last N months
                    startDate = new DateTime(today.Year, today.Month, 1).AddMonths(-lastNMonths + 1);
                    endDate = new DateTime(today.Year, today.Month, 1);

                    monthRange = Enumerable.Range(0, lastNMonths)
                        .Select(i => startDate.AddMonths(i))
                        .ToList();
                }
                else
                {
                    // Case: lastDurationMonth is 0 or null → full report
                    var firstCreatedOn = await _dbContext.PaymentTransaction
                        .MinAsync(pt => (DateTime?)pt.CreatedOn) ?? today;

                    startDate = new DateTime(firstCreatedOn.Year, firstCreatedOn.Month, 1);
                    endDate = new DateTime(today.Year, today.Month, 1);

                    int totalMonths = ((endDate.Year - startDate.Year) * 12) + (endDate.Month - startDate.Month) + 1;

                    monthRange = Enumerable.Range(0, totalMonths)
                        .Select(i => startDate.AddMonths(i))
                        .ToList();
                }

                // 2. Get all unique charger type names
                var allChargerTypes = await _dbContext.ChargerType
                    .Select(ct => ct.ChargerTypeName)
                    .Distinct()
                    .ToListAsync();

                // 3. Join and deduplicate payment transactions
                var monthlyPayments = (
                    from pt in _dbContext.PaymentTransaction
                    join cs in _dbContext.ChargingSessions on pt.ChargingSessionId equals cs.Id
                    where pt.CreatedOn >= startDate && pt.CreatedOn < endDate
                    group new { pt, cs } by new
                    {
                        Month = new DateTime(pt.CreatedOn.Year, pt.CreatedOn.Month, 1),
                        pt.ChargingSessionId,
                        cs.ChargerId,
                        cs.ConnectorId
                    } into g
                    select new
                    {
                        g.Key.Month,
                        g.Key.ChargerId,
                        g.Key.ConnectorId,
                        TotalAmount = g.Max(x => x.pt.TotalAmount)
                    }
                ).ToList();

                // 4. Join with port and charger type
                var paymentsWithType = (
                    from mp in monthlyPayments
                    join port in _dbContext.Port on new { mp.ChargerId, mp.ConnectorId } equals new { port.ChargerId, port.ConnectorId }
                    join ct in _dbContext.ChargerType on port.ChargerTypeId equals ct.Id
                    select new
                    {
                        mp.Month,
                        ct.ChargerTypeName,
                        mp.TotalAmount
                    }
                ).ToList();

                // 5. Group by month and charger type
                var monthlyTotals = paymentsWithType
                    .GroupBy(x => new { x.Month, x.ChargerTypeName })
                    .Select(g => new
                    {
                        g.Key.Month,
                        g.Key.ChargerTypeName,
                        TotalCollection = g.Sum(x => x.TotalAmount)
                    })
                    .ToList();

                // 6. Final cross-join for all months × charger types
                var finalResult = (
                    from month in monthRange
                    from chargerType in allChargerTypes
                    join mt in monthlyTotals on new { Month = month, ChargerTypeName = chargerType }
                        equals new { mt.Month, mt.ChargerTypeName } into gj
                    from result in gj.DefaultIfEmpty()
                    orderby month, chargerType
                    select new PaymentReportByMonth
                    {
                        Month = month.ToString("yyyy-MM"),
                        ChargerType = chargerType,
                        TotalCollection = result?.TotalCollection.ToString() ?? "0"
                    }
                ).ToList();
                if (finalResult.Count > 0)
                    obj.StatusMessage = "Record Found";
                else
                    obj.StatusMessage = "Record not Found";
                obj.StatusCode = 200;
                obj.data = finalResult;

            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpected !");
                obj.StatusMessage = "Operation failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }
    }
}
