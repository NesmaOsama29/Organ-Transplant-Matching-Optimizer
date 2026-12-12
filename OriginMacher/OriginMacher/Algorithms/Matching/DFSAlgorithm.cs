using OrganMacher.Algorithms.Routing;
using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public class DfsAlgorithm : IMatchingAlgorithm
    {
        private readonly IRoutingAlgorithm _router;

        private List<MatchPair> _candidates = new List<MatchPair>();
        private List<MatchPair> _best = new List<MatchPair>();
        private int _bestScore;
        private double _bestMinutes;
        private int _nodes;

        public DfsAlgorithm(IRoutingAlgorithm router)
        {
            _router = router;
        }

        public MatchResult Match(List<Donor> donors, List<Recipient> recipients)
        {
            // Prepare valid pairs BEFORE the timer, so we measure only the search
            _candidates = CandidateBuilder.Build(donors, recipients, _router);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _best = new List<MatchPair>();
            _bestScore = -1;
            _bestMinutes = double.MaxValue;
            _nodes = 0;

            Search(0, donors, new List<MatchPair>());

            stopwatch.Stop();

            return new MatchResult
            {
                Pairs = _best,
                TotalPriority = _bestScore,
                TotalTransportMinutes = _bestMinutes,
                NodesVisited = _nodes,
                ElapsedMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }

        // Go as DEEP as possible first: decide donor by donor, no early rejection.
        private void Search(int donorIndex, List<Donor> donors, List<MatchPair> chosen)
        {
            _nodes++;

            if (donorIndex == donors.Count)
            {
                // Validity is checked only at the END (this is what makes DFS slower
                // than Backtracking, which rejects a bad choice immediately)
                if (!IsValid(chosen)) return;

                int score = chosen.Sum(p => p.PriorityScore);
                double minutes = chosen.Sum(p => p.TransportMinutes);

                bool better = score > _bestScore || (score == _bestScore && minutes < _bestMinutes);
                if (better)
                {
                    _bestScore = score;
                    _bestMinutes = minutes;
                    _best = new List<MatchPair>(chosen);
                }
                return;
            }

            var donor = donors[donorIndex];

            foreach (var pair in _candidates.Where(c => c.DonorId == donor.Id))
            {
                chosen.Add(pair);
                Search(donorIndex + 1, donors, chosen);
                chosen.RemoveAt(chosen.Count - 1);
            }

            // Option: this donor's organ is not allocated to anyone
            Search(donorIndex + 1, donors, chosen);
        }

        // A complete allocation is valid only if no recipient got two organs
        private static bool IsValid(List<MatchPair> chosen)
        {
            return chosen.Select(p => p.RecipientId).Distinct().Count() == chosen.Count;
        }
    }
}