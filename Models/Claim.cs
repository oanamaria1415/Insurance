using System;

namespace Insurance.Models
{
    public class Claim
    {
        public int ClaimID { get; set; }
        public DateTime ClaimDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        public int? PolicyID { get; set; }
        public Policy? Policy { get; set; }

        public int? ProviderID { get; set; }
        public Provider? Provider { get; set; }
    }
}
