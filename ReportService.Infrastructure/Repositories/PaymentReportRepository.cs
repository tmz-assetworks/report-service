using Microsoft.EntityFrameworkCore;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;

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
                List<DateTime> monthList;
                if (lastDurationMonth == null || lastDurationMonth == 0)
                {
                    // Get earliest charger created date
                    var earliestDate = await _dbContext.Charger
                        .MinAsync(c => c.CreatedOn) ?? DateTime.Today;

                    var startMonth = new DateTime(earliestDate.Year, earliestDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    var endMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Utc);

                    monthList = Enumerable.Range(0, ((endMonth.Year - startMonth.Year) * 12) + (endMonth.Month - startMonth.Month) + 1)
                        .Select(offset => startMonth.AddMonths(offset))
                        .ToList();
                }
                else
                {
                    monthList = Enumerable.Range(0, (int)lastDurationMonth)
                        .Select(offset => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-offset))
                        .OrderBy(m => m)
                        .ToList();
                }

                // 2. Get charger types
                var chargerTypes = await _dbContext.ChargerType.Select(ct => new { ct.Id, ct.ChargerTypeName }).ToListAsync();

                // 3. Create month × charger type matrix
                var monthTypePairs = (from m in monthList
                                      from t in chargerTypes
                                      select new { Month = m, ChargerTypeId = t.Id, ChargerTypeName = t.ChargerTypeName })
                                     .ToList();

                // 4. Get chargers with CreatedOn & DeactivationDate

                var chargers = await _dbContext.Port
                    .Include(p => p.Charger)
                    .Select(p => new
                    {
                        p.ChargerId,
                        p.ChargerTypeId,
                        CreatedOn = p.Charger != null ? p.Charger.CreatedOn : (DateTime?)null,
                        DeactivationDate = p.Charger != null ? p.Charger.DeactivationDate : null
                    })
                    .ToListAsync();

                // 5. Calculate available chargers per month & type
                var availability = (from pair in monthTypePairs
                                    let startDate = pair.Month
                                    let endDate = startDate.AddMonths(1).AddDays(-1)
                                    let availableCount = chargers
                                        .Where(c =>
                                            c.ChargerTypeId == pair.ChargerTypeId &&
                                            c.CreatedOn <= endDate &&
                                            (c.DeactivationDate == null || c.DeactivationDate >= startDate))
                                        .Select(p => p.ChargerId)
                                        .Distinct()
                                        .Count()
                                    select new
                                    {
                                        pair.Month,
                                        pair.ChargerTypeId,
                                        pair.ChargerTypeName,
                                        AvailableCount = availableCount
                                    })
                                   .ToList();

                // 6. Get billing configuration (Price) — only active ones
                var billingData = await _dbContext.ClientBillingConfiguration
                                   .Where(b => b.IsActive)
                                   .Select(b => new
                                   {
                                       b.ChargerTypeId,
                                       b.Price,
                                       b.StartMonth,
                                       b.StartYear,
                                       b.EndMonth,
                                       b.EndYear
                                   })
                                   .ToListAsync();

                // Group billing configs by charger type

                var billingLookup = billingData.GroupBy(b => b.ChargerTypeId ?? 0).ToDictionary(g => g.Key, g => g.ToList());

                // 7. Combine availability with billing prices


                var finalResult = availability
                                   .Select(a =>
                                   {
                                       var reportDate = new DateTime( a.Month.Year, a.Month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                                       billingLookup.TryGetValue(a.ChargerTypeId, out var billingList);
                                       var billing = billingList?.FirstOrDefault(b =>
                                           b.StartYear.HasValue && b.StartMonth.HasValue &&
                                           b.EndYear.HasValue && b.EndMonth.HasValue &&

                                           reportDate >= new DateTime( b.StartYear.Value, b.StartMonth.Value, 1, 0, 0, 0, DateTimeKind.Utc) &&
                                           reportDate <= new DateTime( b.EndYear.Value, b.EndMonth.Value, 1, 0, 0, 0, DateTimeKind.Utc)
                                       );

                                       var monthlyPrice = (billing?.Price ?? 0.0) / 12.0;

                                       return new PaymentReportByMonth
                                       {
                                           Month = a.Month.ToString("yyyy-MM"),
                                           ChargerType = a.ChargerTypeName,
                                           AvailableCount = a.AvailableCount,
                                           AnnualCost = billing?.Price ?? 0.0,
                                           TotalCollection = Math.Round(a.AvailableCount * monthlyPrice, 3).ToString()
                                       };
                                   })
                                   .OrderBy(r => r.Month)
                                   .ThenBy(r => r.ChargerType)
                                   .ToList();

                if (finalResult.Count > 0)
                    obj.StatusMessage = "Record Found";
                else
                    obj.StatusMessage = "Record not Found";
                obj.StatusCode = 200;
                obj.data = finalResult;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Error generating payment report");
                obj.StatusCode = 500;
                obj.StatusMessage = "Operation failed!";
                obj.data = null;
            }

            return obj;
        }
    }
}
