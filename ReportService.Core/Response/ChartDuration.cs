namespace ReportService.Core.Response
{
    public class ChartDuration
    {
        public string? Duration { get; set; }
    }

    public class ChartResponse
    {
        public long Counts { get; set; }
        public string? value { get; set; }

    }
    public class ChartResult
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<ChartResponse> Data { get; set; } = new();
    }
    public class InvalidSessionResponse
    {
        public string? Value { get; set; }
        public long InvalidStartTx { get; set; }
        public long InvalidAuthorize { get; set; }

    }

    public class InvalidSessionForChartResponse
    {
        public int StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public List<InvalidSessionResponse>? Data { get; set; }
    }

    public class InvalidBootNotificationDetailDto
    {
        public long Id { get; set; }
        public string? DeviceId { get; set; }
        public string? RequestId { get; set; }
        public string? RequestPayload { get; set; }
        public string? ResponsePayload { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ErrorCode { get; set; }
        public string CreatedOnText =>
        CreatedOn?.ToString("MM-dd-yyyy HH:mm") ?? "-";
    }

    public class InvalidBootNotificationDetailResponse
    {
        public int? StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public List<InvalidBootNotificationDetailDto>? Data { get; set; }
    }

    public class AllLocationNameResponse
    {
        public int StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public List<LocationData>? data { get; set; }
    }

    public class LocationData
    {
        public long Id { get; set; }
        public string? LocationName { get; set; }
    }

    public class InvalidCommandRequest
    {
        public string? RequestType { get; set; }
        public string? Duration { get; set; } 
        public List<int>? LocationIds { get; set; } 
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class AlertChartDto
    {
        public string Value { get; set; } = string.Empty;
        public long Critical { get; set; }
        public long High { get; set; }
        public long Medium { get; set; }
    }

    public class AlertChartResponse
    {
        public int StatusCode { get; set; } = 200;
        public string StatusMessage { get; set; } = "Last 24-hour alerts fetched successfully";
        public List<AlertChartDto> Data { get; set; } = new();
    }




}
