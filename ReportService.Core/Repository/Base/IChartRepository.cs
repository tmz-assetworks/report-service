using ReportService.Core.Response;

namespace ReportService.Core.Repository.Base
{
    public interface IChartRepository
    {
        Task<ChartResult> GetChartData(string duration);
    }
}
