using Microsoft.AspNetCore.Mvc;
using OrganMacher.Algorithms.Matching;
using OrganMacher.Algorithms.Routing;
using OrganMacher.Data;

namespace OriginMacher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompareController : ControllerBase
    {
        private readonly UcsAlgorithm _ucs;
        private readonly AStarAlgorithm _astar;
        private readonly AppDbContext _db;

        public CompareController(UcsAlgorithm ucs, AStarAlgorithm astar, AppDbContext db)
        {
            _ucs = ucs;
            _astar = astar;
            _db = db;
        }

        // Compare the 4 matching algorithms on the SAME data (all use UCS for transport times)
        [HttpGet("matching")]
        public IActionResult Matching()
        {
            var algorithms = new Dictionary<string, IMatchingAlgorithm>
            {
                { "BFS", new BfsAlgorithm(_ucs) },
                { "DFS", new DfsAlgorithm(_ucs) },
                { "Backtracking", new BacktrackingAlgorithm(_ucs) },
                { "BranchAndBound", new BranchAndBoundAlgorithm(_ucs) }
            };

            // Same input for all four, same cap and ordering as Allocate
            var donors = _db.Donors.OrderByDescending(d => d.Id).Take(12).ToList();
            var recipients = _db.Recipients.Take(12).ToList();

            var rows = algorithms.Select(a =>
            {
                var r = a.Value.Match(donors, recipients);
                return new
                {
                    algorithm = a.Key,
                    donorsUsed = donors.Count,
                    recipientsUsed = recipients.Count,
                    totalPriority = r.TotalPriority,
                    totalTransportMinutes = r.TotalTransportMinutes,
                    nodesVisited = r.NodesVisited,
                    elapsedMs = r.ElapsedMs,
                    matches = r.Pairs.Count
                };
            }).ToList();

            return Ok(rows);
        }

        // Compare UCS vs A* on every pair of different hospitals
        [HttpGet("routing")]
        public IActionResult Routing()
        {
            var ids = SeedData.Hospitals.Select(h => h.Id).ToList();
            var rows = new List<object>();

            foreach (var from in ids)
            {
                foreach (var to in ids)
                {
                    if (from >= to) continue;
                    var u = _ucs.FindRoute(from, to);
                    var a = _astar.FindRoute(from, to);
                    rows.Add(new
                    {
                        from,
                        to,
                        ucsMinutes = u.TotalMinutes,
                        astarMinutes = a.TotalMinutes,
                        ucsNodes = u.NodesVisited,
                        astarNodes = a.NodesVisited
                    });
                }
            }
            return Ok(rows);
        }
    }
}