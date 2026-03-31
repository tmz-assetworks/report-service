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
                    log.ResponsePayload != null &&
                    log.CreatedAt.HasValue &&
                    log.CreatedAt >= startDate &&
                    log.CreatedAt <= endDate
                )
                .Select(log => new
                {
                    Hour = log.CreatedAt.Value.Hour,
                    ResponsePayload = log.ResponsePayload
                });

            var rawData = await query.ToListAsync();

            var chartData = Enumerable.Range(0, 24)
                .Select(h => new AlertChartDto
                {
                    Value = $"{h:00}:00",

                    Critical = rawData.Count(x =>
                        x.Hour == h &&
                        (
                            x.ResponsePayload.Contains("Critical") ||
                            x.ResponsePayload.Contains("SecurityEventNotification") ||
                            x.ResponsePayload.Contains("GroundFailure") ||
                            x.ResponsePayload.Contains("ConnectorLockFailure") ||
                            x.ResponsePayload.Contains("PowerSwitchFailure")
                        )),

                    High = rawData.Count(x =>
                        x.Hour == h &&
                        (
                            x.ResponsePayload.Contains("High") ||
                            x.ResponsePayload.Contains("HighTemperature") ||
                            x.ResponsePayload.Contains("EVCommunicationError") ||
                            x.ResponsePayload.Contains("OverVoltage") ||
                            x.ResponsePayload.Contains("OverCurrentFailure")
                        )),

                    Medium = rawData.Count(x =>
                        x.Hour == h &&
                        (
                            x.ResponsePayload.Contains("Medium") ||
                            x.ResponsePayload.Contains("ReaderFailure") ||
                            x.ResponsePayload.Contains("ResetFailure") ||
                            x.ResponsePayload.Contains("WeakSignal") ||
                            x.ResponsePayload.Contains("OtherError")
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
