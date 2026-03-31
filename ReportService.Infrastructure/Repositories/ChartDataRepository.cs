using Microsoft.EntityFrameworkCore;
using ReportService.Core.Models;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Linq.Expressions;

namespace ReportService.Infrastructure.Repositories
{
    public class ChartDataRepository : OcppRepository<OcppEventLog>, IChartRepository
    {
        public ChartDataRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token)
            : base(dbContext, token) { }

        public async Task<ChartResult> GetChartData(string duration)
        {
            duration = string.IsNullOrWhiteSpace(duration) ? APIConstant.Last24Hours : duration;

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
                    x.ResponsePayload.StartsWith("[4")); // optional: make prefix configurable

            List<ChartResponse> chartData = duration switch
            {
                APIConstant.Last24Hours => await GetHourlyData(query),
                APIConstant.Last3Months or  "Last90Days" => await GetMonthlyData(query),
                _ => await GetDailyData(query)
            };

            return new ChartResult { Data = chartData };
        }

        private static DateTime GetStartDate(string duration, DateTime endDate) =>
            duration switch
            {
                APIConstant.OneWeek => endDate.AddDays(-7),
                APIConstant.CurrentMonth => new DateTime(endDate.Year, endDate.Month, 1, 0, 0, 0, DateTimeKind.Utc),
                APIConstant.Last3Months => endDate.AddMonths(-3),
                _ => endDate.AddHours(-24)
            };

        private async Task<List<ChartResponse>> GetHourlyData(IQueryable<OcppEventLog> query)
        {
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddHours(-24);

            // Generate 24-hour timeline
            var hours = Enumerable.Range(0, 24)
                .Select(h => new { Hour = (startDate.Hour + h) % 24 })
                .ToList();

            // Aggregate actual data per hour
            var data = await query
                .Where(x => x.CreatedAt.HasValue)
                .GroupBy(x => x.CreatedAt.Value.Hour)
                .Select(g => new { Hour = g.Key, Count = g.LongCount() })
                .ToListAsync();

            // Left join hours with data
            var result = hours
                .GroupJoin(
                    data,
                    h => h.Hour,
                    d => d.Hour,
                    (h, g) => new ChartResponse
                    {
                        value = $"{h.Hour:00}:00",
                        Counts = g.FirstOrDefault()?.Count ?? 0
                    })
                .OrderBy(x => x.value)
                .ToList();

            return result;
        }

        private async Task<List<ChartResponse>> GetDailyData(IQueryable<OcppEventLog> query)
        {
            return await GetAggregatedData(
                query,
                x => x.CreatedAt.Value.Date,
                date => date.ToString("yyyy-MM-dd"));
        }

        private async Task<List<ChartResponse>> GetMonthlyData(IQueryable<OcppEventLog> query)
        {
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddMonths(-3);

            // Generate last 3 months timeline
            var months = Enumerable.Range(0, 3)
                .Select(i => startDate.AddMonths(i))
                .Select(d => new { Year = d.Year, Month = d.Month })
                .ToList();

            // Aggregate data from query
            var data = await query
                .GroupBy(x => new { x.CreatedAt.Value.Year, x.CreatedAt.Value.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.LongCount() })
                .ToListAsync();

            // Left join months with data
            var result = months
                .GroupJoin(
                    data,
                    m => (m.Year, m.Month),
                    d => (d.Year, d.Month),
                    (m, g) => new ChartResponse
                    {
                        value = $"{m.Month:00}-{m.Year}",
                        Counts = g.FirstOrDefault()?.Count ?? 0
                    })
                .OrderBy(x => x.value)
                .ToList();

            return result;
        }

        private static async Task<List<ChartResponse>> GetAggregatedData<TKey>(
            IQueryable<OcppEventLog> query,
            Expression<Func<OcppEventLog, TKey>> groupBy,
            Func<TKey, string> labelSelector)
        {
            var data = await query
                .GroupBy(groupBy)
                .Select(g => new { g.Key, Count = g.LongCount() })
                .OrderBy(x => x.Key)
                .ToListAsync();

            return data.Select(x => new ChartResponse
            {
                value = labelSelector(x.Key),
                Counts = x.Count
            }).ToList();
        }
    }
}