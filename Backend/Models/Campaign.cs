namespace AdCampaignDashboard.Models
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Budget { get; set; }
    }

    public class CampaignData
    {
        public List<Campaign> Campaigns { get; set; } = new();
    }

    public class StatusUpdateRequest
    {
        public string NewStatus { get; set; } = string.Empty;
    }

    public class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
    }
}
