using Microsoft.AspNetCore.Mvc;
using OrganMacher.Algorithms.Routing;
using OrganMacher.Data;
using OrganMatcher.Models;

namespace OriginMacher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly UcsAlgorithm _ucs;
        private readonly AStarAlgorithm _astar;
        private readonly AppDbContext _db;

        // Max hours each organ stays viable (same values as CompatibilityService)
        private static readonly Dictionary<OrganType, double> MaxHours = new()
        {
            { OrganType.Heart, 4 },
            { OrganType.Lung, 6 },
            { OrganType.Kidney, 24 },
            { OrganType.Liver, 12 }
        };

        public SearchController(UcsAlgorithm ucs, AStarAlgorithm astar, AppDbContext db)
        {
            _ucs = ucs;
            _astar = astar;
            _db = db;
        }

        // Example: GET /api/Search?organ=Kidney&bloodType=A&hospital=NileSpecialized
        [HttpGet]
        public IActionResult Search(OrganType organ, BloodType bloodType, HospitalName hospital,
                                    [FromQuery] PatientInfo patient)
        {
            int hospitalId = (int)hospital;
            IRoutingAlgorithm router = _astar;

            var results = new List<object>();
            var rejected = new List<object>();

            // Read donors from the database, so newly registered donors appear here
            foreach (var donor in _db.Donors.Where(d => d.Organ == organ).ToList())
            {
                string donorHospital = GetHospitalName(donor.HospitalId);

                // 1) Blood check (no transport needed)
                if (!CompatibilityService_Blood(donor.BloodType, bloodType))
                {
                    rejected.Add(Reject(donor, donorHospital, "Blood type is not compatible"));
                    continue;
                }

                // 2) Organ already too old before transport
                if (donor.HoursSinceRetrieval > MaxHours[organ])
                {
                    rejected.Add(Reject(donor, donorHospital, "Organ already passed its viability limit"));
                    continue;
                }

                // 3) Shortest route from donor hospital to patient hospital
                var route = router.FindRoute(donor.HospitalId, hospitalId);
                if (!route.Found)
                {
                    rejected.Add(Reject(donor, donorHospital, "No route between the hospitals"));
                    continue;
                }

                // 4) Organ must still be viable when it arrives
                double hoursAtArrival = donor.HoursSinceRetrieval + route.TotalMinutes / 60.0;
                if (hoursAtArrival > MaxHours[organ])
                {
                    rejected.Add(Reject(donor, donorHospital, "Organ would expire during transport"));
                    continue;
                }

                results.Add(new
                {
                    donorName = donor.Name,
                    bloodType = donor.BloodType.ToString(),
                    organ = donor.Organ.ToString(),
                    donorHospital,
                    patientHospital = GetHospitalName(hospitalId),
                    hoursSinceRetrieval = donor.HoursSinceRetrieval,
                    hoursRemainingAtArrival = Math.Round(MaxHours[organ] - hoursAtArrival, 2),
                    path = route.Path,
                    pathNames = route.Path.Select(GetHospitalName).ToList(),
                    totalMinutes = route.TotalMinutes,
                    totalDistance = route.TotalDistance,
                    nodesVisited = route.NodesVisited
                });
            }

            // Best first: shortest transport time
            var ordered = results
                .OrderBy(r => (double)r.GetType().GetProperty("totalMinutes")!.GetValue(r)!)
                .Select((r, i) => new { rank = i + 1, donor = r })
                .ToList();

            return Ok(new { patient, results = ordered });
        }

        // Hospitals and roads are fixed, so they stay in SeedData
        private static string GetHospitalName(int id) =>
            SeedData.Hospitals.First(h => h.Id == id).Name;

        private static object Reject(Donor d, string hospital, string reason) =>
            new { donorName = d.Name, bloodType = d.BloodType.ToString(), donorHospital = hospital, reason };

        // Same blood table as CompatibilityService
        private static bool CompatibilityService_Blood(BloodType donor, BloodType recipient)
        {
            return donor switch
            {
                BloodType.O => true,
                BloodType.A => recipient == BloodType.A || recipient == BloodType.AB,
                BloodType.B => recipient == BloodType.B || recipient == BloodType.AB,
                BloodType.AB => recipient == BloodType.AB,
                _ => false
            };
        }
    }
}