namespace ReportService.Core.Entities
{
    public partial class SubscriptionPlanType
    {
        public long Id { get; set; }
        public string PlanTypeName { get; set; }
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
