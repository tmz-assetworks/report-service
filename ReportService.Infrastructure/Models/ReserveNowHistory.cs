using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.Models
{
    public class ReserveNowHistory
    {
        public int Id { get; set; }
        public string DeviceId { get; set; }
        public int Connector_id { get; set; }
        public bool? Isreserve { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }

    }
}
