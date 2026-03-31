using ReportService.Core.Response;

namespace ReportService.Core.Repository.Base
{
    public interface IInvalidSessionRepository
    {
        Task<InvalidSessionForChartResponse> GetInvalidSessionChartData(string Duration);
    }
}
