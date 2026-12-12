using Microsoft.AspNetCore.Mvc;
using OrganMacher.Algorithms.Matching;
using OrganMacher.Algorithms.Routing;
using OrganMacher.Data;

namespace OriginMacher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly UcsAlgorithm _ucs;
        private readonly AStarAlgorithm _astar;

        public TestController(UcsAlgorithm ucs, AStarAlgorithm astar)
        {
            _ucs = ucs;
            _astar = astar;
        }

        // Compare UCS vs A* on one route
        [HttpGet("route")]
        public IActionResult Route(int from, int to)
        {
            return Ok(new
            {
                ucs = _ucs.FindRoute(from, to),
                astar = _astar.FindRoute(from, to)
            });
        }

        // Run Backtracking using UCS for the transport times
        [HttpGet("match")]
        public IActionResult Match()
        {
            var algo = new BacktrackingAlgorithm(_ucs);
            return Ok(algo.Match(SeedData.Donors, SeedData.Recipients));
        }

        [HttpGet("dfs")]
        public IActionResult Dfs()
        {
            var algo = new DfsAlgorithm(_ucs);
            return Ok(algo.Match(SeedData.Donors, SeedData.Recipients));
        }
        [HttpGet("bfs")]
        public IActionResult Bfs()
        {
            var algo = new BfsAlgorithm(_ucs);
            return Ok(algo.Match(SeedData.Donors, SeedData.Recipients));
        }
        [HttpGet("bnb")]
        public IActionResult Bnb()
        {
            var algo = new BranchAndBoundAlgorithm(_ucs);
            return Ok(algo.Match(SeedData.Donors, SeedData.Recipients));
        }
    }
}