using Microsoft.EntityFrameworkCore;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;

namespace ReportService.Infrastructure.Repositories
{
    public class AvialableChargerRepository : OcppRepository<AvialableChargerResponse>, IAvialableChargerRepository
    {
        public AvialableChargerRepository(Infrastructure.DBContext.dbContext dbContext, Helper.TokenBase token) : base(dbContext, token)
        {
        }
        public async Task<AvialableChargerResponse> GetAvialableChargerByMonthDuration(int? lastDurationMonth)
        {
            AvialableChargerResponse obj = new AvialableChargerResponse();
            try
            {
                var lastNMonths = 0;
                if (lastDurationMonth != null) 
                { 
                    lastNMonths = (int)lastDurationMonth; 
                }
                var today = DateTime.Today;
                List<DateTime> monthList;

                if (lastNMonths > 0)
                {
                    var startDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-lastNMonths + 1);
                    monthList = Enumerable.Range(0, lastNMonths)
                        .Select(i => startDate.AddMonths(i))
                        .ToList();
                }
                else
                {
                    var firstCreatedOn = await _dbContext.Charger.MinAsync(c => c.CreatedOn) ?? today;
                    var startDate = new DateTime(firstCreatedOn.Year, firstCreatedOn.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    var totalMonths = ((today.Year - startDate.Year) * 12) + (today.Month - startDate.Month) + 1;

                    monthList = Enumerable.Range(0, totalMonths)
                        .Select(i => startDate.AddMonths(i))
                        .ToList();
                }

                var chargerTypes = await _dbContext.ChargerType
                                    .Select(ct => new { ChargerTypeId = ct.Id, ct.ChargerTypeName })
                                    .ToListAsync();

                var monthTypePairs = (from month in monthList
                                      from type in chargerTypes
                                      select new
                                      {
                                          MonthStart = month,
                                          type.ChargerTypeId,
                                          type.ChargerTypeName
                                      }).ToList();

                var portData = await _dbContext.Port
                                .Include(p => p.Charger)
                                .Select(p => new
                                {
                                    p.ChargerId,
                                    p.ChargerTypeId,
                                    CreatedOn = p.Charger != null ? p.Charger.CreatedOn : (DateTime?)null,
                                    DeactivationDate = p.Charger != null ? p.Charger.DeactivationDate : null
                                })
                                .ToListAsync();

                var availableChargers = (
                    from month in monthList
                    from port in portData
                    where port.CreatedOn <= month.AddMonths(1).AddDays(-1) &&
                          (port.DeactivationDate == null || port.DeactivationDate >= month)
                    select new
                    {
                        MonthStart = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc),
                        port.ChargerTypeId,
                        port.ChargerId
                    })
                    .Distinct()
                    .GroupBy(x => new { x.MonthStart, x.ChargerTypeId })
                    .Select(g => new
                    {
                        g.Key.MonthStart,
                        ChargerTypeId = g.Key.ChargerTypeId,
                        Count = g.Select(x => x.ChargerId).Distinct().Count()
                    })
                    .ToList();

                var result = (from pair in monthTypePairs
                              join ac in availableChargers
                                  on new { pair.MonthStart, pair.ChargerTypeId } equals new { ac.MonthStart, ac.ChargerTypeId }
                                  into gj
                              from sub in gj.DefaultIfEmpty()
                              select new AvialableChargerByMonth
                              {
                                  Month = pair.MonthStart.ToString("yyyy-MM"),
                                  ChargerType = pair.ChargerTypeName,
                                  AvialableChargerCount = sub != null ? sub.Count : 0
                              })
                             .OrderBy(r => r.Month)
                             .ThenBy(r => r.ChargerType)
                             .ToList();
                if (result.Count > 0)
                    obj.StatusMessage = "Record Found";
                else
                    obj.StatusMessage = "Record not Found";
                obj.StatusCode = 200;
                obj.data = result;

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
