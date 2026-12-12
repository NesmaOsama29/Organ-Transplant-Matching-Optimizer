namespace OrganMatcher.Models
{
    public enum BloodType { A, B, AB, O }

    public enum OrganType { Kidney, Liver, Heart, Lung }
    public enum HospitalName
    {
        CairoGeneral = 1,
        DeltaMedical = 2,
        AlexandriaUniversity = 3,
        NileSpecialized = 4,
        TantaTeaching = 5
    }
    public class Hospital
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
    }
}