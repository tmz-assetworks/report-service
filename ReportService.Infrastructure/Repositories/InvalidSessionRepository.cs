using Microsoft.EntityFrameworkCore;
using ReportService.Core.Models;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;

namespace ReportService.Infrastructure.Repositories
{
    public class InvalidSessionRepository : OcppRepository<OcppEventLog>, IInvalidSessionRepository
    {
        public InvalidSessionRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext, token)
        {

        }

        public async Task<InvalidSessionForChartResponse> GetInvalidSessionChartData(string Duration)
        {
            DateTime endDate = DateTime.UtcNow;
            DateTime startDate;

            Duration = string.IsNullOrEmpty(Duration) ? APIConstant.Last24Hours : Duration;

            switch (Duration)
            {
                case APIConstant.OneWeek:
                    startDate = endDate.AddDays(-7);
                    break;

                case APIConstant.CurrentMonth:
                    startDate = new DateTime(endDate.Year, endDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    break;

                case APIConstant.Last3Months:
                    startDate = endDate.AddMonths(-3);
                    break;

                default:
                    startDate = endDate.AddHours(-24);
                    Duration = APIConstant.Last24Hours;
                    break;
            }

            var baseQuery = _dbContext.OcppEventLogs
                .AsNoTracking()
                .Where(x =>
                    x.ResponsePayload != null &&
                    x.CreatedAt.HasValue &&
                    x.CreatedAt >= startDate &&
                    x.CreatedAt <= endDate
                );

            // Invalid StartTransaction
            var invalidStartQuery = baseQuery
                .Where(x =>
                    x.RequestType == APIConstant.StartTransaction &&
                    (
                        // Exact status match (avoid false positives)
                        x.ResponsePayload.Contains("\"status\":\"Rejected\"") ||
                        x.ResponsePayload.Contains("\"status\":\"Invalid\"")

                        //CRITICAL: transactionId = 0 (your data case)
                        || x.ResponsePayload.Contains("\"transactionId\":0")
                        // transactionId missing completely
                        || !x.ResponsePayload.Contains("\"transactionId\"")
                    )
                );

            // Invalid Authorize (Optimized)
            var invalidAuthorizeQuery = baseQuery
                .Where(x =>
                    x.RequestType == APIConstant.Authorize &&
                    (
                        x.ResponsePayload.Contains("\"status\":\"Invalid\"") ||
                        x.ResponsePayload.Contains("\"status\":\"Blocked\"") ||
                        x.ResponsePayload.Contains("\"status\":\"Expired\"") ||
                        x.ResponsePayload.Contains("\"status\":\"ConcurrentTx\"")
                    )
                );

            List<InvalidSessionResponse> chartData;

            //Last 24 Hours
            if (Duration == APIConstant.Last24Hours)
            {
                var startData = await invalidStartQuery
                    .GroupBy(x => x.CreatedAt.Value.Hour)
                    .Select(g => new { Hour = g.Key, Count = g.LongCount() })
                    .ToListAsync();

                var authData = await invalidAuthorizeQuery
                    .GroupBy(x => x.CreatedAt.Value.Hour)
                    .Select(g => new { Hour = g.Key, Count = g.LongCount() })
                    .ToListAsync();

                chartData = Enumerable.Range(0, 24)
                    .Select(h => new InvalidSessionResponse
                    {
                        Value = $"{h:00}:00",
                        InvalidStartTx = startData.FirstOrDefault(x => x.Hour == h)?.Count ?? 0,
                        InvalidAuthorize = authData.FirstOrDefault(x => x.Hour == h)?.Count ?? 0
                    })
                    .ToList();
            }

            //Last 3 Months
            else if (Duration == APIConstant.Last3Months)
            {
                var startData = await invalidStartQuery
                    .GroupBy(x => new { x.CreatedAt.Value.Year, x.CreatedAt.Value.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Count = g.LongCount() })
                    .ToListAsync();

                var authData = await invalidAuthorizeQuery
                    .GroupBy(x => new { x.CreatedAt.Value.Year, x.CreatedAt.Value.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Count = g.LongCount() })
                    .ToListAsync();

                chartData = startData
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .Select(x => new InvalidSessionResponse
                    {
                        Value = $"{x.Month:D2}-{x.Year}",
                        InvalidStartTx = x.Count,
                        InvalidAuthorize = authData
                            .FirstOrDefault(a => a.Month == x.Month && a.Year == x.Year)?.Count ?? 0
                    })
                    .ToList();
            }

            // Daily
            else
            {
                var startData = await invalidStartQuery
                    .GroupBy(x => x.CreatedAt.Value.Date)
                    .Select(g => new { Date = g.Key, Count = g.LongCount() })
                    .ToListAsync();

                var authData = await invalidAuthorizeQuery
                    .GroupBy(x => x.CreatedAt.Value.Date)
                    .Select(g => new { Date = g.Key, Count = g.LongCount() })
                    .ToListAsync();

                chartData = startData
                    .OrderBy(x => x.Date)
                    .Select(x => new InvalidSessionResponse
                    {
                        Value = x.Date.ToString("yyyy-MM-dd"),
                        InvalidStartTx = x.Count,
                        InvalidAuthorize = authData
                            .FirstOrDefault(a => a.Date == x.Date)?.Count ?? 0
                    })
                    .ToList();
            }

            return new InvalidSessionForChartResponse
            {
                StatusCode = 200,
                StatusMessage = "Invalid Sessions fetched successfully",
                Data = chartData
            };
        }
    }
}
