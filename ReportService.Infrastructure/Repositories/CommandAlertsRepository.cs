    using Microsoft.EntityFrameworkCore;
    using ReportService.Core.Models;
    using ReportService.Core.Repository.Base;
    using ReportService.Core.Response;
    using ReportService.Helper;
    using ReportService.Infrastructure.Helper;
    using ReportService.Infrastructure.Repositories.Repository;

    namespace ReportService.Infrastructure.Repositories
    {
        public class CommandAlertsRepository: OcppRepository<OcppEventLog>, ICommandAlertsRepository
        {
            public CommandAlertsRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext, token)
            {

            }

            public async Task<AlertChartResponse> GetCommandAlert(string Duration)
            {
                var endDate = DateTime.UtcNow;

                Duration = string.IsNullOrEmpty(Duration)
                    ? APIConstant.Last24Hours
                    : Duration;

                var startDate = Duration switch
                {
                    APIConstant.OneWeek => endDate.AddDays(-7),

                    APIConstant.CurrentMonth =>
                        new DateTime(endDate.Year, endDate.Month, 1, 0, 0, 0, DateTimeKind.Utc),

                    APIConstant.Last3Months => endDate.AddMonths(-3),

                    _ => endDate.AddHours(-24)
                };

                var query = _dbContext.OcppEventLogs
                    .AsNoTracking()
                    .Where(log =>
                        log.RequestType == "StatusNotification" &&
                        log.RequestPayload != null &&
                        log.CreatedAt.HasValue &&
                        log.CreatedAt >= startDate &&
                        log.CreatedAt <= endDate
                    )
                    .Select(log => new
                    {
                        Hour = log.CreatedAt.Value.Hour,
                        RequestPayload = log.RequestPayload
                    });

                var rawData = await query.ToListAsync();

                var chartData = Enumerable.Range(0, 24)
                    .Select(h => new AlertChartDto
                    {
                        Value = $"{h:00}:00",

                        Critical = rawData.Count(x =>
                            x.Hour == h &&
                            (
                                x.RequestPayload.Contains("Critical") ||
                                x.RequestPayload.Contains("GroundFailure") ||
                                x.RequestPayload.Contains("ConnectorLockFailure") ||
                                x.RequestPayload.Contains("PowerSwitchFailure")
                            )),

                        High = rawData.Count(x =>
                            x.Hour == h &&
                            (
                                x.RequestPayload.Contains("High") ||
                                x.RequestPayload.Contains("HighTemperature") ||
                                x.RequestPayload.Contains("EVCommunicationError") ||
                                x.RequestPayload.Contains("OverVoltage") ||
                                x.RequestPayload.Contains("OverCurrentFailure")
                            )),

                        Medium = rawData.Count(x =>
                            x.Hour == h &&
                            (
                                x.RequestPayload.Contains("Medium") ||
                                x.RequestPayload.Contains("ReaderFailure") ||
                                x.RequestPayload.Contains("ResetFailure") ||
                                x.RequestPayload.Contains("WeakSignal") ||
                                x.RequestPayload.Contains("OtherError")
                            ))
                    })
                    .ToList();

                return new AlertChartResponse
                {
                    StatusCode = 200,
                    StatusMessage = "Alerts fetched successfully",
                    Data = chartData
                };
            }
        }
    }
