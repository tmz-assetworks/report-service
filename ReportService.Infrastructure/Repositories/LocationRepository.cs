using Microsoft.EntityFrameworkCore;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;

namespace ReportService.Infrastructure.Repositories
{
    public class LocationRepository : OcppRepository<UpcomingSessionBOForChartResponse>,ILocationRepository
    {
        private readonly TokenBase _tokenBase;
        public LocationRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext, token)
        {
            _tokenBase = token;
        }
        public async Task<List<long>> GetAllLocationIdByObjectId()
        {
            var role = _tokenBase.getRole();
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return await _dbContext.Locations.Select(location => location.Id).ToListAsync();
            }
            var objectId = _tokenBase.getObjectId();
            var userId = await _dbContext.Users.Where(u => u.ObjectId == objectId).Select(u => u.Id).FirstOrDefaultAsync();
            if (userId == 0)
            {
                return new List<long>();
            }

            return await (from location in _dbContext.Locations
                          join userMap in _dbContext.OperatorUserMapper
                              on location.Id equals userMap.LocationId
                          where userMap.UserId == userId
                          select location.Id).ToListAsync();
        }

        public Task<LevelIIntervalDuration> GetAllLevelIIntervalDuration(string duration)
        {
            var obj = new LevelIIntervalDuration();
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            if (duration == "7")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";
            }
            else if (duration == "30")
            {
                duration = "28";
                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";
            }
            else if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
            }
            obj.duration = duration;
            obj.laveltype = laveltype;
            obj.interval = interval;
            return Task.FromResult(obj);
        }
    }
}
