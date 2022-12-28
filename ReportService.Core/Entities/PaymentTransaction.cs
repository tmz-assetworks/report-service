using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ReportService.Core.Entities
{
    public partial class PaymentTransaction
    {
        public long Id { get; set; }
        public long PricePlanId { get; set; }
        public long SubscriptionPlanId { get; set; }
        public decimal SalesTax { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal ParkingFee { get; set; }
        public decimal Tax { get; set; }
        public decimal GracePeriod { get; set; }
        public long CurrencyId { get; set; }
        public string ConsumedEnergy { get; set; }
        public long ConsumedTime { get; set; }
        public long PriceTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public int ChargingSessionId { get; set; }
        public int PaymentStatus { get; set; }
        public int CardType { get; set; }
        public string? Remark { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public long LocationId { get; set; }
        public string? VIN { get; set; }
        public string? RFID { get; set; }

    }
}
