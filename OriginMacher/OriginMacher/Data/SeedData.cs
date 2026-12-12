using OrganMatcher.Models;

namespace OrganMacher.Data
{
    public static class SeedData
    {
        public static List<Hospital> Hospitals { get; } = new List<Hospital>
        {
            new Hospital { Id = 1, Name = "Cairo General Hospital",         X = 0, Y = 0 },
            new Hospital { Id = 2, Name = "Delta Medical Center",           X = 3, Y = 4 },
            new Hospital { Id = 3, Name = "Alexandria University Hospital", X = 6, Y = 0 },
            new Hospital { Id = 4, Name = "Nile Specialized Hospital",      X = 8, Y = 5 },
            new Hospital { Id = 5, Name = "Tanta Teaching Hospital",        X = 5, Y = 8 },
        };

        public static List<Road> Roads { get; } = new List<Road>
        {
            new Road { FromHospitalId = 1, ToHospitalId = 2, Distance = 6, TravelTimeMinutes = 90 },
            new Road { FromHospitalId = 1, ToHospitalId = 3, Distance = 7, TravelTimeMinutes = 105 },
            new Road { FromHospitalId = 2, ToHospitalId = 3, Distance = 6, TravelTimeMinutes = 90 },
            new Road { FromHospitalId = 2, ToHospitalId = 5, Distance = 5, TravelTimeMinutes = 75 },
            new Road { FromHospitalId = 3, ToHospitalId = 4, Distance = 6, TravelTimeMinutes = 90 },
            new Road { FromHospitalId = 4, ToHospitalId = 5, Distance = 5, TravelTimeMinutes = 75 },
            new Road { FromHospitalId = 2, ToHospitalId = 4, Distance = 7, TravelTimeMinutes = 105 },
        };

        public static List<Donor> Donors { get; } = new List<Donor>
        {
            new Donor { Name = "Ahmed Hassan",  BloodType = BloodType.O,  Organ = OrganType.Kidney, HospitalId = 1, HoursSinceRetrieval = 2,   Age = 35, WeightKg = 80, HasInfection = false },
            new Donor { Name = "Mona Salem",    BloodType = BloodType.A,  Organ = OrganType.Heart,  HospitalId = 3, HoursSinceRetrieval = 1.5, Age = 40, WeightKg = 65, HasInfection = false },
            new Donor { Name = "Omar Khaled",   BloodType = BloodType.B,  Organ = OrganType.Liver,  HospitalId = 2, HoursSinceRetrieval = 5,   Age = 28, WeightKg = 75, HasInfection = false },
            new Donor { Name = "Sara Ibrahim",  BloodType = BloodType.AB, Organ = OrganType.Lung,   HospitalId = 5, HoursSinceRetrieval = 7,   Age = 50, WeightKg = 60, HasInfection = false },
            new Donor { Name = "Youssef Nabil", BloodType = BloodType.O,  Organ = OrganType.Heart,  HospitalId = 4, HoursSinceRetrieval = 3.5, Age = 33, WeightKg = 85, HasInfection = false },
            new Donor { Name = "Hoda Fouad",    BloodType = BloodType.B,  Organ = OrganType.Kidney, HospitalId = 5, HoursSinceRetrieval = 4,   Age = 45, WeightKg = 68, HasInfection = false },
            new Donor { Name = "Adel Mansour",  BloodType = BloodType.O,  Organ = OrganType.Liver,  HospitalId = 4, HoursSinceRetrieval = 3,   Age = 38, WeightKg = 90, HasInfection = false },
            new Donor { Name = "Rania Gamal",   BloodType = BloodType.A,  Organ = OrganType.Lung,   HospitalId = 1, HoursSinceRetrieval = 2,   Age = 30, WeightKg = 62, HasInfection = false },

          
            new Donor { Name = "Karim Zayed",   BloodType = BloodType.A,  Organ = OrganType.Kidney, HospitalId = 2, HoursSinceRetrieval = 6,   Age = 55, WeightKg = 78, HasInfection = false },
            new Donor { Name = "Layla Fathy",   BloodType = BloodType.O,  Organ = OrganType.Kidney, HospitalId = 3, HoursSinceRetrieval = 1,   Age = 29, WeightKg = 58, HasInfection = false },
            new Donor { Name = "Tamer Ashour",  BloodType = BloodType.AB, Organ = OrganType.Kidney, HospitalId = 4, HoursSinceRetrieval = 30,  Age = 42, WeightKg = 88, HasInfection = false },
            new Donor { Name = "Nadia Refaat",  BloodType = BloodType.A,  Organ = OrganType.Liver,  HospitalId = 1, HoursSinceRetrieval = 2,   Age = 36, WeightKg = 66, HasInfection = true  },
            new Donor { Name = "Hazem Lotfy",   BloodType = BloodType.O,  Organ = OrganType.Liver,  HospitalId = 5, HoursSinceRetrieval = 14,  Age = 48, WeightKg = 82, HasInfection = false },
            new Donor { Name = "Salma Barakat", BloodType = BloodType.B,  Organ = OrganType.Liver,  HospitalId = 3, HoursSinceRetrieval = 4,   Age = 31, WeightKg = 64, HasInfection = false },
            new Donor { Name = "Walid Anwar",   BloodType = BloodType.O,  Organ = OrganType.Heart,  HospitalId = 2, HoursSinceRetrieval = 0.5, Age = 27, WeightKg = 77, HasInfection = false },
            new Donor { Name = "Dalia Shawky",  BloodType = BloodType.B,  Organ = OrganType.Heart,  HospitalId = 1, HoursSinceRetrieval = 1,   Age = 52, WeightKg = 70, HasInfection = false },
            new Donor { Name = "Fady Morcos",   BloodType = BloodType.AB, Organ = OrganType.Heart,  HospitalId = 5, HoursSinceRetrieval = 2.5, Age = 44, WeightKg = 95, HasInfection = false },
            new Donor { Name = "Heba Sobhy",    BloodType = BloodType.O,  Organ = OrganType.Lung,   HospitalId = 3, HoursSinceRetrieval = 1,   Age = 26, WeightKg = 55, HasInfection = false },
            new Donor { Name = "Ramy Eid",      BloodType = BloodType.B,  Organ = OrganType.Lung,   HospitalId = 2, HoursSinceRetrieval = 3,   Age = 39, WeightKg = 80, HasInfection = false },
            new Donor { Name = "Yasmin Tawfik", BloodType = BloodType.A,  Organ = OrganType.Lung,   HospitalId = 4, HoursSinceRetrieval = 8,   Age = 34, WeightKg = 59, HasInfection = false },
        };

        public static List<Recipient> Recipients { get; } = new List<Recipient>
        {
            new Recipient { Id = 1,  Name = "Laila Mostafa", BloodType = BloodType.A,  NeededOrgan = OrganType.Kidney, HospitalId = 4, PriorityScore = 9,  IsEligible = true,  Age = 42, WeightKg = 72, HasDiabetes = true  },
            new Recipient { Id = 2,  Name = "Karim Adel",    BloodType = BloodType.AB, NeededOrgan = OrganType.Heart,  HospitalId = 1, PriorityScore = 8,  IsEligible = true,  Age = 47, WeightKg = 68, HasDiabetes = false },
            new Recipient { Id = 3,  Name = "Nour Fathy",    BloodType = BloodType.B,  NeededOrgan = OrganType.Liver,  HospitalId = 5, PriorityScore = 6,  IsEligible = true,  Age = 33, WeightKg = 74, HasDiabetes = false },
            new Recipient { Id = 4,  Name = "Hany Samir",    BloodType = BloodType.O,  NeededOrgan = OrganType.Kidney, HospitalId = 3, PriorityScore = 7,  IsEligible = false, Age = 60, WeightKg = 85, HasDiabetes = true  },
            new Recipient { Id = 5,  Name = "Dina Wael",     BloodType = BloodType.O,  NeededOrgan = OrganType.Lung,   HospitalId = 2, PriorityScore = 5,  IsEligible = true,  Age = 29, WeightKg = 56, HasDiabetes = false },
            new Recipient { Id = 6,  Name = "Tarek Ashraf",  BloodType = BloodType.A,  NeededOrgan = OrganType.Heart,  HospitalId = 5, PriorityScore = 10, IsEligible = true,  Age = 51, WeightKg = 90, HasDiabetes = true  },
            new Recipient { Id = 7,  Name = "Samy Zaki",     BloodType = BloodType.B,  NeededOrgan = OrganType.Kidney, HospitalId = 2, PriorityScore = 7,  IsEligible = true,  Age = 38, WeightKg = 79, HasDiabetes = false },
            new Recipient { Id = 8,  Name = "Mariam Essam",  BloodType = BloodType.AB, NeededOrgan = OrganType.Liver,  HospitalId = 1, PriorityScore = 9,  IsEligible = true,  Age = 45, WeightKg = 63, HasDiabetes = false },
            new Recipient { Id = 9,  Name = "Wael Sabry",    BloodType = BloodType.AB, NeededOrgan = OrganType.Lung,   HospitalId = 4, PriorityScore = 4,  IsEligible = true,  Age = 36, WeightKg = 70, HasDiabetes = false },
            new Recipient { Id = 10, Name = "Hala Younes",   BloodType = BloodType.O,  NeededOrgan = OrganType.Kidney, HospitalId = 5, PriorityScore = 3,  IsEligible = true,  Age = 31, WeightKg = 61, HasDiabetes = false },
        };
    }
}