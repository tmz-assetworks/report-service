using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Response
{
    public class MilesAddedByLocation
    {
        public class MilesAddedByLocationChartResponse
        {
            public MilesAddedByLocationChartResponse()
            {
                data = new List<MilesAddedByLocationResponse>();
            }
            public int StatusCode { get; set; }
            public string StatusMessage { get; set; }
            public List<MilesAddedByLocationResponse> data { get; set; }
        

        }
        public class MilesAddedByLocationResponse
        {


            public double RangeAdded { get; set; }
            public string Times { get; set; }
            public string svalue { get; set; }


        }
    }
}
