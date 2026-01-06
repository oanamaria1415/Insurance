using System;

namespace Insurance.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public DateTime PaidOn { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }

        public int? PolicyID { get; set; }
        public Policy? Policy { get; set; }
    }
}
