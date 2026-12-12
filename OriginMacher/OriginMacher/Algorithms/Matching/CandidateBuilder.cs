using OrganMacher.Algorithms.Routing;
using OrganMacher.Services;
using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public static class CandidateBuilder
    {
        // Builds every donor-recipient pair that is valid INCLUDING transport time
        public static List<MatchPair> Build(List<Donor> donors, List<Recipient> recipients, IRoutingAlgorithm router)
        {
            var candidates = new List<MatchPair>();

            foreach (var d in donors)
            {
                foreach (var r in recipients)
                {
                    // Cheap check first (no transport): skip the route search if it already fails
                    if (!CompatibilityService.IsCompatible(d, r, 0)) continue;

                    var route = router.FindRoute(d.HospitalId, r.HospitalId);
                    if (!route.Found) continue;

                    // Full check again, now with the real transport time
                    if (!CompatibilityService.IsCompatible(d, r, route.TotalMinutes)) continue;

                    candidates.Add(new MatchPair
                    {
                        DonorId = d.Id,
                        DonorName = d.Name,
                        RecipientId = r.Id,
                        RecipientName = r.Name,
                        PriorityScore = r.PriorityScore,
                        TransportMinutes = route.TotalMinutes,
                        Path = route.Path
                    });
                }
            }
            return candidates;
        }
    }
}