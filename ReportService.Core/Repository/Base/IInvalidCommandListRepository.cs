using ReportService.Core.Response;

namespace ReportService.Core.Repository.Base
{
    public interface IInvalidCommandListRepository
    {
        Task<InvalidBootNotificationDetailResponse> GetInvalidCommandList(string? RequestType, string? Duration, List<long> locationIds, DateTime? StartDate, DateTime? EndDate);
        Task<List<LocationData>> GetAllLocationName();

    }
}
