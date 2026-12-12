using OrganMacher.Algorithms.Routing;
using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public class BfsAlgorithm : IMatchingAlgorithm
    {
        private readonly IRoutingAlgorithm _router;

        public BfsAlgorithm(IRoutingAlgorithm router)
        {
            _router = router;
        }

        public MatchResult Match(List<Donor> donors, List<Recipient> recipients)
        {
            // Prepare valid pairs BEFORE the timer, so we measure only the search
            var candidates = CandidateBuilder.Build(donors, recipients, _router);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            int nodes = 0;
            List<MatchPair> best = new List<MatchPair>();
            int bestScore = -1;
            double bestMinutes = double.MaxValue;

            // A state = the decisions made so far (one decision per donor, level by level)
            var queue = new Queue<List<MatchPair>>();
            queue.Enqueue(new List<MatchPair>());

            // Level = how many donors have been decided so far
            for (int level = 0; level < donors.Count; level++)
            {
                var donor = donors[level];
                int levelSize = queue.Count;

                // Expand EVERY state of the current level before going deeper
                for (int i = 0; i < levelSize; i++)
                {
                    var state = queue.Dequeue();
                    nodes++;

                    // Option 1: give this donor's organ to each valid recipient
                    foreach (var pair in candidates.Where(c => c.DonorId == donor.Id))
                    {
                        var next = new List<MatchPair>(state) { pair };
                        queue.Enqueue(next);
                    }

                    // Option 2: this donor's organ is not allocated
                    queue.Enqueue(new List<MatchPair>(state));
                }
            }

            // Every state left in the queue is a complete allocation (all donors decided)
            while (queue.Count > 0)
            {
                var state = queue.Dequeue();
                nodes++;

                // Validity is checked only at the end, like DFS
                if (state.Select(p => p.RecipientId).Distinct().Count() != state.Count) continue;

                int score = state.Sum(p => p.PriorityScore);
                double minutes = state.Sum(p => p.TransportMinutes);

                bool better = score > bestScore || (score == bestScore && minutes < bestMinutes);
                if (better)
                {
                    bestScore = score;
                    bestMinutes = minutes;
                    best = state;
                }
            }

            stopwatch.Stop();

            return new MatchResult
            {
                Pairs = best,
                TotalPriority = bestScore,
                TotalTransportMinutes = bestMinutes,
                NodesVisited = nodes,
                ElapsedMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
    }
}