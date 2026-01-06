using System;
using System.Collections.Generic;

namespace Insurance.Models
{
    public class Policy
    {
        public int PolicyID { get; set; }
        public string PolicyNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal BasePremium { get; set; }

        public int? CustomerID { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<Claim>? Claims { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}
