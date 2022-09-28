using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Response
{
    public class MT_CO2SavedResponse
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }

        public List<MTCo2SavedEnergy> data { get; set; }
    }


    public class MTCo2SavedEnergy
    {
        public double value { get; set; }
        public string svalue { get; set; }
        public string times { get; set; }
    }

    public class MT_CO2SavedRequest
    {

        public List<int>? locationIds { get; set; }
        public string duration { get; set; }
        public string operatorId { get; set; }

    }
}
