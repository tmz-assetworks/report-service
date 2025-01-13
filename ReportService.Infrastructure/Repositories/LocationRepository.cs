using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
//using ReportService.Core.Responses;
//using PortalRestService.Core.Responses;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Text;

namespace ReportService.Infrastructure.Repositories
{
    public class LocationRepository : OcppRepository<UpcomingSessionBOForChartResponse>,ILocationRepository
    {
        TokenBase _tokenBase;
        public LocationRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext, token)
        {
            _tokenBase = token;
        }
        public async Task<List<long>> GetAllLocationIdByObjectId()
        {
            return await (_tokenBase.getRole().ToLower() == "admin" ? (from location in _dbContext.Locations select location.Id).ToListAsync()
            : (from location in _dbContext.Locations
                  join userMap in _dbContext.OperatorUserMapper.Where(x => x.UserId == (_dbContext.Users.Where(z => z.ObjectId.Equals(_tokenBase.getObjectId())).FirstOrDefault().Id))
                                                                                        on location.Id equals userMap.LocationId
                  select location.Id).ToListAsync());
        }
    }
}
