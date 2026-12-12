namespace OrganMatcher.Models
{
    public class DonorRequest
    {
        public string Name { get; set; } = "";
        public BloodType BloodType { get; set; }
        public OrganType Organ { get; set; }
        public int HospitalId { get; set; }
        public int Age { get; set; }
        public double WeightKg { get; set; }
    }
}