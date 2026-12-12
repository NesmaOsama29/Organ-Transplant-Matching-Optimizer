using OrganMatcher.Models;

namespace OrganMacher.Services
{
    public class CompatibilityService
    {
        
        private  static bool IsBloodCompatible(BloodType donor, BloodType recipient)
        {
            switch (donor) {

                case BloodType.O:
                    return true;
                case BloodType.A:
                    return recipient==BloodType.A||recipient==BloodType.AB;
                case BloodType.B:
                    return recipient == BloodType.B || recipient == BloodType.AB;
                case BloodType.AB:
                    return recipient == BloodType.AB;
            }
            return false;
        }
        private static readonly Dictionary<OrganType, double> MaxHours = new Dictionary<OrganType, double>
{
    { OrganType.Heart, 4 },
    { OrganType.Lung, 6 },
    { OrganType.Kidney, 24 },
    { OrganType.Liver, 12 }
};

        public static bool IsCompatible(Donor donor, Recipient recipient, double transportMinutes)
        {
            if (donor.Organ != recipient.NeededOrgan) return false;
            if (!IsBloodCompatible(donor.BloodType, recipient.BloodType)) return false;
            if (!recipient.IsEligible) return false;

            // Hours already passed + transport time must stay within the organ's limit
            double hoursAtArrival = donor.HoursSinceRetrieval + transportMinutes / 60.0;
            if (hoursAtArrival > MaxHours[donor.Organ]) return false;

            return true;
        }
    }
}
