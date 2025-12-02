using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Entities.Charger
{
  
    public class ChargingSessionByLocationChartBO
    {

        public long Counts { get; set; }
        public string ChargingStatus { get; set; }

        public string? times { get; set; }
        public string?  svalue { get; set; }
        public string? Color { get; set; }
    }
    public class ChargingSessionByLocationForChartResponse
    {
        public ChargingSessionByLocationForChartResponse()
        {
            data = new List<ChargingSessionByLocationChartBO>();
        }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<ChargingSessionByLocationChartBO> data { get; set; }
    }
    public class ChargingSessionLenghtByLocationChartBO
    {

        public int? SessionLenght { get; set; }
       
        public string? times { get; set; }
        public string? svalue { get; set; }
        public int ? SessionLenghtInMinutes { get; set; }
      
    }
    public class ChargingSessionLenghtByLocationForChartResponse
    {
        public ChargingSessionLenghtByLocationForChartResponse()
        {
            data = new List<ChargingSessionLenghtByLocationChartBO>();
        }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<ChargingSessionLenghtByLocationChartBO> data { get; set; }
    }
    public class GasolinegallonChart
    {

        public string? Gasolinegallon { get; set; }

        public string? times { get; set; }
        public string? svalue { get; set; }

    }
    public class GasolinegallonChartResponse
    {
        public GasolinegallonChartResponse()
        {
            data = new List<GasolinegallonChart>();
        }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<GasolinegallonChart> data { get; set; }
    }
}
