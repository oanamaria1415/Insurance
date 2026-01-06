using System.Collections.Generic;

namespace Insurance.Models
{
    public class Provider
    {
        public int ProviderID { get; set; }
        public string Name { get; set; }
        public string ProviderType { get; set; }
        public string City { get; set; }

        public ICollection<Claim>? Claims { get; set; }
    }
}
