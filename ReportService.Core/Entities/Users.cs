namespace ReportService.Core.Entities
{
    public class Users
    {
        public long Id { get; set; }
        public string ObjectId { get; set; }
        public string UserPrincipalName { get; set; }
        public string name { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }
        public long? CustomerID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public long? CountryID { get; set; }
        public long StateID { get; set; }
        public string ZipCode { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public long LoginFailCount { get; set; }
        public bool IsLocked { get; set; }
        public bool IsActive { get; set; }
        public string Otp { get; set; }
        public DateTime OtpDateTime { get; set; }
        public string CityName { get; set; }
        public string? ImagePath { get; set; }
        public bool NotificationEnable { get; set; }
    }
}
