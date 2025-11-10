using System.Collections.Generic;

namespace AspnetCoreMvcFull.Models
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int TotalRequestTypes { get; set; }

        public List<Request> RecentRequests { get; set; } = new();
    }
}
