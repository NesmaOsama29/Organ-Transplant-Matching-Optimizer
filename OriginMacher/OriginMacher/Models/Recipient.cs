namespace OrganMatcher.Models
{
    public class Recipient
    {
        public bool HasDiabetes { get; set; }
        public bool HasHypertension { get; set; }
        public int Age { get; set; }
        public double WeightKg { get; set; }
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public BloodType BloodType { get; set; }
        public OrganType NeededOrgan { get; set; }
        public int HospitalId { get; set; }
        public int PriorityScore { get; set; }
        public bool IsEligible { get; set; }
    }
}