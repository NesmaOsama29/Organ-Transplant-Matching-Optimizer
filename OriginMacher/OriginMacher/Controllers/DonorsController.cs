using Microsoft.AspNetCore.Mvc;
using OrganMacher.Data;
using OrganMatcher.Models;

namespace OriginMacher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public DonorsController(AppDbContext db) { _db = db; }

        [HttpPost]
        public IActionResult Register(DonorRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Name is required.");

            if (!_db.Hospitals.Any(h => h.Id == request.HospitalId))
                return BadRequest("Unknown hospital id.");

            var donor = new Donor
            {
                Name = request.Name,
                BloodType = request.BloodType,
                Organ = request.Organ,
                HospitalId = request.HospitalId,
                HoursSinceRetrieval = 0,
                Age = request.Age,
                WeightKg = request.WeightKg,
                HasInfection = false
            };

            _db.Donors.Add(donor);
            _db.SaveChanges();

            return Ok(new { message = "Donor registered", donor.Id, donor.Name });
        }
    }
}