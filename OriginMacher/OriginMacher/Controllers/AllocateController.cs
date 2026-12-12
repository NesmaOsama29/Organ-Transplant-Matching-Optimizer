using OrganMatcher.Models;
using Microsoft.AspNetCore.Mvc;
using OrganMacher.Algorithms.Matching;
using OrganMacher.Algorithms.Routing;
using OrganMacher.Data;

namespace OriginMacher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AllocateController : ControllerBase
    {
        private readonly UcsAlgorithm _ucs;
        private readonly AppDbContext _db;

        public AllocateController(UcsAlgorithm ucs, AppDbContext db)
        {
            _ucs = ucs;
            _db = db;
        }

        [HttpGet]
        public IActionResult Allocate(MatchingAlgorithmType algorithm = MatchingAlgorithmType.BranchAndBound)
        {
            IMatchingAlgorithm algo = algorithm switch
            {
                MatchingAlgorithmType.BFS => new BfsAlgorithm(_ucs),
                MatchingAlgorithmType.DFS => new DfsAlgorithm(_ucs),
                MatchingAlgorithmType.Backtracking => new BacktrackingAlgorithm(_ucs),
                _ => new BranchAndBoundAlgorithm(_ucs)
            };

            // Read from the database; cap the size so BFS/DFS don't explode.
            // Newest donors first, so newly registered donors are included.
            var donors = _db.Donors.OrderByDescending(d => d.Id).Take(12).ToList();
            var recipients = _db.Recipients.Take(12).ToList();

            var r = algo.Match(donors, recipients);

            return Ok(new
            {
                algorithm = algorithm.ToString(),
                donorsUsed = donors.Count,
                recipientsUsed = recipients.Count,
                totalPriority = r.TotalPriority,
                totalTransportMinutes = r.TotalTransportMinutes,
                nodesVisited = r.NodesVisited,
                elapsedMs = r.ElapsedMs,
                allocations = r.Pairs.Select(p => new
                {
                    donor = p.DonorName,
                    recipient = p.RecipientName,
                    pathNames = p.Path.Select(id => SeedData.Hospitals.First(h => h.Id == id).Name),
                    minutes = p.TransportMinutes,
                    priority = p.PriorityScore
                })
            });
        }
    }
}