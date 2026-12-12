namespace OrganMatcher.Models
{
    public class Road
    {
        public int FromHospitalId { get; set; }
        public int ToHospitalId { get; set; }
        public double Distance { get; set; }
        public double TravelTimeMinutes { get; set; }
    }
}