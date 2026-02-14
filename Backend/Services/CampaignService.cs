using AdCampaignDashboard.Models;
using System.Text.Json;

namespace AdCampaignDashboard.Services
{
    public class CampaignService
    {
        private CampaignData _campaignData;
        private readonly object _lock = new();

        public CampaignService()
        {
            LoadCampaigns();
        }

        private void LoadCampaigns()
        {
            try
            {
                // Try multiple possible paths
                var possiblePaths = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "campaigns.json"),
                    Path.Combine(AppContext.BaseDirectory, "campaigns.json"),
                    "campaigns.json"
                };

                string? jsonString = null;
                string? foundPath = null;

                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        jsonString = File.ReadAllText(path);
                        foundPath = path;
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"✗ File not found at: {path}");
                    }
                }

                if (jsonString == null)
                {
                    _campaignData = new CampaignData();
                    return;
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                _campaignData = JsonSerializer.Deserialize<CampaignData>(jsonString, options) 
                    ?? new CampaignData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR loading campaigns: {ex.Message}");
                _campaignData = new CampaignData();
            }
        }

        public List<Campaign> GetAllCampaigns()
        {
            lock (_lock)
            {
                return new List<Campaign>(_campaignData.Campaigns);
            }
        }

        public Campaign? GetCampaignById(int id)
        {
            lock (_lock)
            {
                return _campaignData.Campaigns.FirstOrDefault(c => c.Id == id);
            }
        }

        public (bool success, string? error) UpdateCampaignStatus(int id, string newStatus)
        {
            lock (_lock)
            {
                var campaign = _campaignData.Campaigns.FirstOrDefault(c => c.Id == id);
                
                if (campaign == null)
                {
                    return (false, "Campaign not found");
                }

                if (!IsValidStatusTransition(campaign.Status, newStatus))
                {
                    return (false, $"Invalid status transition from '{campaign.Status}' to '{newStatus}'. " +
                                   "Active campaigns can only be changed to Paused.");
                }

                campaign.Status = newStatus;
                return (true, null);
            }
        }

        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {

            var validStatuses = new[] { "Active", "Paused", "Archived" };
            if (!validStatuses.Contains(newStatus))
            {
                return false;
            }

            if (currentStatus == "Active" && newStatus == "Archived")
            {
                return false;
            }

            if (currentStatus == newStatus)
            {
                return true;
            }

            return true;
        }
    }
}
