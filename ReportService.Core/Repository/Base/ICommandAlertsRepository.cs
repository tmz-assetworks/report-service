using ReportService.Core.Response;

namespace ReportService.Core.Repository.Base
{
    public interface ICommandAlertsRepository
    {
        Task<AlertChartResponse> GetCommandAlert(string Duration);
    }
}
