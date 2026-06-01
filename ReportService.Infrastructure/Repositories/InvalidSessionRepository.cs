    using Microsoft.EntityFrameworkCore;
    using ReportService.Core.Models;
    using ReportService.Core.Repository.Base;
    using ReportService.Core.Response;
    using ReportService.Helper;
    using ReportService.Infrastructure.Helper;
    using ReportService.Infrastructure.Repositories.Repository;

    namespace ReportService.Infrastructure.Repositories
    {
        public class InvalidSessionRepository
            : OcppRepository<OcppEventLog>, IInvalidSessionRepository
        {
            public InvalidSessionRepository(
                Infrastructure.DBContext.dbContext dbContext,
                TokenBase token)
                : base(dbContext, token)
                {
                    
                }

            public async Task<InvalidSessionForChartResponse>GetInvalidSessionChartData(string Duration)
            {
                Duration = string.IsNullOrWhiteSpace(Duration) ? APIConstant.Last24Hours: Duration.Trim();

                var endDate = DateTime.UtcNow;
                var startDate = GetStartDate(Duration, endDate);

                var baseQuery = BuildBaseQuery(startDate, endDate);

                var invalidStartQuery =
                    ApplyInvalidStartTransactionFilter(baseQuery);

                var invalidAuthorizeQuery =
                    ApplyInvalidAuthorizeFilter(baseQuery);

                List<InvalidSessionResponse> chartData = Duration switch
                {
                    APIConstant.Last24Hours =>
                        await GetHourlyData(
                            invalidStartQuery,
                            invalidAuthorizeQuery,
                            endDate),

                    APIConstant.Last3Months =>
                        await GetMonthlyData(
                            invalidStartQuery,
                            invalidAuthorizeQuery,
                            startDate,
                            endDate),

                    _ =>
                        await GetDailyData(
                            invalidStartQuery,
                            invalidAuthorizeQuery,
                            startDate,
                            endDate)
                };

                return new InvalidSessionForChartResponse
                {
                    StatusCode = 200,
                    StatusMessage =
                        "Invalid Sessions fetched successfully",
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

        private IQueryable<OcppEventLog> BuildBaseQuery(
                DateTime startDate,
                DateTime endDate)
            {
                return _dbContext.OcppEventLogs
                    .AsNoTracking()
                    .Where(x =>
                        x.CreatedAt.HasValue &&
                        x.CreatedAt.Value >= startDate &&
                        x.CreatedAt.Value <= endDate);
            }

            private static IQueryable<OcppEventLog>
                ApplyInvalidStartTransactionFilter(
                    IQueryable<OcppEventLog> query)
            {
                return query.Where(x =>
                    x.RequestType == APIConstant.StartTransaction &&
                    (
                        x.ResponsePayload == null ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"Invalid\"%") ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"Rejected\"%") ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"transactionId\":0%") ||

                        !EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"transactionId\"%")
                    ));
            }

            private static IQueryable<OcppEventLog>
                ApplyInvalidAuthorizeFilter(
                    IQueryable<OcppEventLog> query)
            {
                return query.Where(x =>
                    x.RequestType == APIConstant.Authorize &&
                    x.ResponsePayload != null &&
                    (
                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"Invalid\"%") ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"Blocked\"%") ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"Expired\"%") ||

                        EF.Functions.Like(
                            x.ResponsePayload,
                            "%\"ConcurrentTx\"%")
                    ));
            }

            private static List<DateTime> BuildDateRange(
                DateTime start,
                DateTime end)
            {
                var totalDays =
                    (end.Date - start.Date).Days + 1;

                return Enumerable.Range(0, totalDays)
                    .Select(i => start.Date.AddDays(i))
                    .ToList();
            }

            private async Task<List<InvalidSessionResponse>>
                GetHourlyData(
                    IQueryable<OcppEventLog> startQuery,
                    IQueryable<OcppEventLog> authQuery,
                    DateTime endDate)
            {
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

                var startData = await startQuery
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

                var authData = await authQuery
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

                var startDict = startData.ToDictionary(
                    x => new DateTime(
                        x.Year,
                        x.Month,
                        x.Day,
                        x.Hour,
                        0,
                        0,
                        DateTimeKind.Utc),
                    x => x.Count);

                var authDict = authData.ToDictionary(
                    x => new DateTime(
                        x.Year,
                        x.Month,
                        x.Day,
                        x.Hour,
                        0,
                        0,
                        DateTimeKind.Utc),
                    x => x.Count);

                return hourlySlots
                    .OrderBy(x => x)
                    .Select(slot => new InvalidSessionResponse
                    {
                        Value = slot.ToString("HH:00"),

                        InvalidStartTx =
                            startDict.GetValueOrDefault(slot, 0),

                        InvalidAuthorize =
                            authDict.GetValueOrDefault(slot, 0)
                    })
                    .ToList();
            }

            private async Task<List<InvalidSessionResponse>>
                GetDailyData(
                    IQueryable<OcppEventLog> startQuery,
                    IQueryable<OcppEventLog> authQuery,
                    DateTime startDate,
                    DateTime endDate)
            {
                var dates = BuildDateRange(startDate, endDate);

                var startData = await startQuery
                    .GroupBy(x => x.CreatedAt!.Value.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.LongCount()
                    })
                    .ToDictionaryAsync(
                        x => x.Date,
                        x => x.Count);

                var authData = await authQuery
                    .GroupBy(x => x.CreatedAt!.Value.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.LongCount()
                    })
                    .ToDictionaryAsync(
                        x => x.Date,
                        x => x.Count);

                return dates
                    .Select(date => new InvalidSessionResponse
                    {
                        Value = date.ToString("yyyy-MM-dd"),

                        InvalidStartTx =
                            startData.GetValueOrDefault(date, 0),

                        InvalidAuthorize =
                            authData.GetValueOrDefault(date, 0)
                    })
                    .ToList();
            }

            private async Task<List<InvalidSessionResponse>>
                GetMonthlyData(
                    IQueryable<OcppEventLog> startQuery,
                    IQueryable<OcppEventLog> authQuery,
                    DateTime startDate,
                    DateTime endDate)
            {
                var monthStart = new DateTime(
                    startDate.Year,
                    startDate.Month,
                    1,
                    0,
                    0,
                    0,
                    DateTimeKind.Utc);

                var monthEnd = new DateTime(
                    endDate.Year,
                    endDate.Month,
                    1,
                    0,
                    0,
                    0,
                    DateTimeKind.Utc);

                var totalMonths =
                    ((monthEnd.Year - monthStart.Year) * 12) +
                    monthEnd.Month - monthStart.Month + 1;

                var months = Enumerable.Range(0, totalMonths)
                    .Select(i => monthStart.AddMonths(i))
                    .ToList();

                var startData = await startQuery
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

                var authData = await authQuery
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
                    .Select(month => new InvalidSessionResponse
                    {
                        Value =
                            $"{month.Month:00}-{month.Year}",

                        InvalidStartTx =
                            startData.GetValueOrDefault(
                                $"{month.Month:00}-{month.Year}", 0),

                        InvalidAuthorize =
                            authData.GetValueOrDefault(
                                $"{month.Month:00}-{month.Year}", 0)
                    })
                    .ToList();
            }
        }
    }