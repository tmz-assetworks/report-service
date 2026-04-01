using Microsoft.EntityFrameworkCore;
using ReportService.Core.Models;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;

namespace ReportService.Infrastructure.Repositories
{
    public class ChartDataRepository : OcppRepository<OcppEventLog>, IChartRepository
    {
        public ChartDataRepository(
            Infrastructure.DBContext.dbContext dbContext,
            TokenBase token)
            : base(dbContext, token)
        {
        }

        public async Task<ChartResult> GetChartData(string duration)
        {
            duration = string.IsNullOrWhiteSpace(duration)
                ? "Last24Hours"
                : duration.Trim();

            var endDate = DateTime.UtcNow;
            var startDate = GetStartDate(duration, endDate);


            var query = _dbContext.OcppEventLogs
                .AsNoTracking()
                .Where(x =>
                    x.RequestType == APIConstant.BootNotification &&
                    x.ResponsePayload != null &&
                    x.CreatedAt.HasValue &&
                    x.CreatedAt >= startDate &&
                    x.CreatedAt <= endDate &&
                    (
                        x.ResponsePayload.Contains("INACTIVE_CHARGER") ||
                        x.ResponsePayload.Contains("FormationViolation") ||
                        x.ResponsePayload.Contains("InternalError") ||
                        x.ResponsePayload.Contains("NotSupported") ||
                        x.ResponsePayload.Contains("OccurrenceConstraintViolation") ||
                        x.ResponsePayload.Contains("SecurityError")||
                        x.ResponsePayload.Contains("Rejected")||
                        x.ResponsePayload.Contains("Invalid")
                    ));

            var chartData = duration switch
            {
                "Last24Hours" => await GetHourlyData(query, endDate),
                "Last90Days" => await GetMonthlyData(query, startDate, endDate),
                _ => await GetDailyData(query, startDate, endDate)
            };

            return new ChartResult
            {
                Data = chartData
            };
        }

        private static DateTime GetStartDate(string duration, DateTime endDate)
        {
            return duration switch
            {
                "Last7Days" => endDate.Date.AddDays(-6),
                "Last30Days" => endDate.Date.AddDays(-29),
                "Last90Days" => endDate.AddMonths(-3),
                _ => endDate.AddHours(-24)
            };
        }

        private static List<DateTime> BuildDateRange(DateTime start, DateTime end)
        {
            var totalDays = (end.Date - start.Date).Days + 1;

            return Enumerable.Range(0, totalDays)
                .Select(i => start.Date.AddDays(i))
                .ToList();
        }

        private async Task<List<ChartResponse>> GetHourlyData(
        IQueryable<OcppEventLog> query,
        DateTime endDate)
        {
            // normalize to exact current hour
            endDate = new DateTime(
                endDate.Year,
                endDate.Month,
                endDate.Day,
                endDate.Hour,
                0,
                0,
                DateTimeKind.Utc);

            var startDate = endDate.AddHours(-23);

            var hourlySlots = Enumerable.Range(0, 24)
                .Select(i => startDate.AddHours(i))
                .ToList();

            var data = await query
                .Where(x => x.CreatedAt.HasValue)
                .GroupBy(x => new
                {
                    x.CreatedAt!.Value.Year,
                    x.CreatedAt.Value.Month,
                    x.CreatedAt.Value.Day,
                    x.CreatedAt.Value.Hour
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    g.Key.Day,
                    g.Key.Hour,
                    Count = g.LongCount()
                })
                .ToListAsync();

            var groupedData = data.ToDictionary(
                x => new DateTime(x.Year, x.Month, x.Day, x.Hour, 0, 0, DateTimeKind.Utc),
                x => x.Count);

            return hourlySlots
                .OrderBy(x => x)   // force ascending
                .Select(slot => new ChartResponse
                {
                    value = slot.ToString("HH:00"),
                    Counts = groupedData.GetValueOrDefault(slot, 0)
                })
                .ToList();
        }
        private async Task<List<ChartResponse>> GetDailyData(
            IQueryable<OcppEventLog> query,
            DateTime startDate,
            DateTime endDate)
        {
            var dates = BuildDateRange(startDate, endDate);

            var data = await query
                .GroupBy(x => x.CreatedAt!.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.LongCount()
                })
                .ToDictionaryAsync(x => x.Date, x => x.Count);

            return dates
                .Select(date => new ChartResponse
                {
                    value = date.ToString("yyyy-MM-dd"),
                    Counts = data.GetValueOrDefault(date, 0)
                })
                .ToList();
        }

        private async Task<List<ChartResponse>> GetMonthlyData(
            IQueryable<OcppEventLog> query,
            DateTime startDate,
            DateTime endDate)
        {
            var monthStart = new DateTime(startDate.Year,startDate.Month,1,0,0,0,DateTimeKind.Utc);

            var monthEnd = new DateTime(endDate.Year,endDate.Month,1,0,0,0,DateTimeKind.Utc);

            var totalMonths =
                ((monthEnd.Year - monthStart.Year) * 12) +
                monthEnd.Month - monthStart.Month + 1;

            var months = Enumerable.Range(0, totalMonths)
                .Select(i => monthStart.AddMonths(i))
                .ToList();

            var data = await query
                .GroupBy(x => new
                {
                    x.CreatedAt!.Value.Year,
                    x.CreatedAt!.Value.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.LongCount()
                })
                .ToDictionaryAsync(
                    x => $"{x.Month:00}-{x.Year}",
                    x => x.Count);

            return months
                .Select(month => new ChartResponse
                {
                    value = $"{month.Month:00}-{month.Year}",
                    Counts = data.GetValueOrDefault(
                        $"{month.Month:00}-{month.Year}", 0)
                })
                .ToList();
        }
    }
}