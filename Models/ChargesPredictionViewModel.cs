using System.ComponentModel.DataAnnotations;

namespace Insurance.Models
{
    public class ChargesPredictionViewModel
    {
        [Range(0, 120)]
        public float Age { get; set; }

        [Required]
        public string Sex { get; set; } 

        [Range(0, 100)]
        public float Bmi { get; set; }

        [Range(0, 20)]
        public float Children { get; set; }

       
        public bool Smoker { get; set; }


        [Required]
        public string Region { get; set; } 

        public float? PredictedCharges { get; set; }
    }
}
