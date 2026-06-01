using Microsoft.EntityFrameworkCore;
using ReportService.Core.Entities;
using ReportService.Core.Models;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;

namespace ReportService.Infrastructure.Repositories
{
    public sealed class InvalidCommandListRepository : OcppRepository<OcppEventLog>, IInvalidCommandListRepository
    {
        private readonly ILocationRepository _locationRepository;
        private readonly TokenBase _tokenBase;
        private sealed class LogChargerQueryModel
        {
            public OcppEventLog Log { get; init; } = default!;
            public Charger Charger { get; init; } = default!;
        }

        public InvalidCommandListRepository(
            Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository,
            TokenBase token)
            : base(dbContext, token)
        {
            _tokenBase = token;
            _locationRepository = locationRepository;
        }
        public async Task<InvalidBootNotificationDetailResponse> GetInvalidCommandList(string? RequestType, string? Duration, List<long> locationIds, DateTime? StartDate, DateTime? EndDate)
        {
            if (locationIds.Count == 0)
            {
                locationIds = await _locationRepository.GetAllLocationIdByObjectId();
            }
           
            (DateTime fromDate, DateTime toDate) = ResolveDateRange(Duration, StartDate, EndDate);
            
            var query = BuildBaseQuery(fromDate, toDate, locationIds);

            query = RequestType switch
            {
                "Invalid Boot Notifications" => ApplyInvalidBootFilter(query),
                "Invalid Sessions" => ApplyInvalidSessionFilter(query),
                _ => throw new ArgumentException("Invalid requestType")
            };

            var result = await query
                .OrderByDescending(x => x.Log.CreatedAt)
                .Select(x => new InvalidBootNotificationDetailDto
                {
                    Id = x.Log.Id,
                    DeviceId = x.Log.DeviceId,
                    RequestId = x.Log.RequestId,
                    RequestPayload = x.Log.RequestPayload,
                    ResponsePayload = x.Log.ResponsePayload,
                    ErrorCode = x.Log.ErrorCode,
                    CreatedOn = x.Log.CreatedAt
                })
                .ToListAsync();

            return new InvalidBootNotificationDetailResponse
            {
                StatusCode = 200,
                StatusMessage = $"Invalid {RequestType} records fetched successfully",
                Data = result
            };
        }

        private static (DateTime StartDate, DateTime EndDate) ResolveDateRange(
          string? duration,
          DateTime? startDate,
          DateTime? endDate)
        {
            if (startDate.HasValue && endDate.HasValue)
            {
                return (startDate.Value, endDate.Value);
            }

            var toDate = DateTime.Now;

            duration = string.IsNullOrWhiteSpace(duration)
                ? APIConstant.Last24Hours
                : duration;

            var fromDate = duration switch
            {
                APIConstant.OneWeek => toDate.AddDays(-7),

                APIConstant.CurrentMonth =>
                    new DateTime(toDate.Year, toDate.Month, 1),

                APIConstant.Last3Months =>
                    new DateTime(toDate.Year, toDate.Month, 1).AddMonths(-2),

                _ => toDate.AddHours(-24)
            };

            return (fromDate, toDate);
        }

        private IQueryable<LogChargerQueryModel> BuildBaseQuery(
         DateTime startDate,
         DateTime endDate,
         List<long> locationIds)
        {
            return from log in _dbContext.OcppEventLogs.AsNoTracking()

                   join charger in _dbContext.Charger.AsNoTracking()
                       on log.DeviceId equals charger.ChargeBoxId

                   where log.ResponsePayload != null
                         && log.CreatedAt.HasValue
                         && log.CreatedAt >= startDate
                         && log.CreatedAt <= endDate
                         && locationIds.Contains(charger.LocationId)

                   select new LogChargerQueryModel
                   {
                       Log = log,
                       Charger = charger
                   };
        }

        private static IQueryable<LogChargerQueryModel> ApplyInvalidBootFilter(IQueryable<LogChargerQueryModel> query)
        {
            return query.Where(x =>
                x.Log.RequestType == APIConstant.BootNotification && x.Log.ErrorCode != null);
        }

        private static IQueryable<LogChargerQueryModel> ApplyInvalidSessionFilter(
       IQueryable<LogChargerQueryModel> query)
        {
            return query.Where(x =>
                x.Log.RequestType == APIConstant.StartTransaction && x.Log.ErrorCode != null);
        }
        public async Task<List<LocationData>> GetAllLocationName()
        {
            List<long> locationIds = await _locationRepository.GetAllLocationIdByObjectId();

            return await _dbContext.Locations
                .AsNoTracking()
                .Where(x => locationIds.Contains(x.Id) &&
                            !string.IsNullOrEmpty(x.LocationName))
                .OrderBy(x => x.LocationName)
                .Select(x => new LocationData
                {
                    Id = x.Id,
                    LocationName = x.LocationName
                })
                .ToListAsync();
        }
    }
}
