using OrganMatcher.Models;

public class Donor
{
    public int Age { get; set; }
    public double WeightKg { get; set; }
    public bool HasInfection { get; set; }
    public bool IsSmoker { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public BloodType BloodType { get; set; }
    public OrganType Organ { get; set; }
    public int HospitalId { get; set; }
    public double HoursSinceRetrieval { get; set; }
}


