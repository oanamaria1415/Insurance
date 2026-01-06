using System.Collections.Generic;

namespace Insurance.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }
        public decimal Bmi { get; set; }
        public int Children { get; set; }
        public string Smoker { get; set; }
        public string Region { get; set; }

        public ICollection<Policy>? Policies { get; set; }
    }
}
