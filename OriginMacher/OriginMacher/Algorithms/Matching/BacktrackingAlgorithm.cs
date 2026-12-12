using OrganMacher.Algorithms.Routing;
using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public class BacktrackingAlgorithm : IMatchingAlgorithm
    {
        private readonly IRoutingAlgorithm _router;

        private List<MatchPair> _candidates = new List<MatchPair>();
        private List<MatchPair> _current = new List<MatchPair>();
        private List<MatchPair> _best = new List<MatchPair>();
        private int _bestScore;
        private double _bestMinutes;
        private int _nodes;

        public BacktrackingAlgorithm(IRoutingAlgorithm router)
        {
            _router = router;
        }

        public MatchResult Match(List<Donor> donors, List<Recipient> recipients)
        {
            // Routing + compatibility are prepared BEFORE the timer starts,
            // so we only measure the search itself
            _candidates = CandidateBuilder.Build(donors, recipients, _router);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _current = new List<MatchPair>();
            _best = new List<MatchPair>();
            _bestScore = -1;
            _bestMinutes = double.MaxValue;
            _nodes = 0;

            Search(0, donors, new HashSet<int>(), 0, 0);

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

        // Decide, donor by donor, who gets this donor's organ
        private void Search(int donorIndex, List<Donor> donors, HashSet<int> usedRecipients, int score, double minutes)
        {
            _nodes++;

            // All donors decided: this is a complete valid allocation
            if (donorIndex == donors.Count)
            {
                bool better = score > _bestScore || (score == _bestScore && minutes < _bestMinutes);
                if (better)
                {
                    _bestScore = score;
                    _bestMinutes = minutes;
                    _best = new List<MatchPair>(_current);
                }
                return;
            }

            var donor = donors[donorIndex];

            // Try every valid recipient for this donor
            foreach (var pair in _candidates.Where(c => c.DonorId == donor.Id))
            {
                // Reject: this recipient already got an organ from another donor
                if (usedRecipients.Contains(pair.RecipientId)) continue;

                // Choose
                usedRecipients.Add(pair.RecipientId);
                _current.Add(pair);

                Search(donorIndex + 1, donors, usedRecipients, score + pair.PriorityScore, minutes + pair.TransportMinutes);

                // Backtrack: undo the choice and try the next option
                _current.RemoveAt(_current.Count - 1);
                usedRecipients.Remove(pair.RecipientId);
            }

            // Also try: this donor's organ is not allocated to anyone
            Search(donorIndex + 1, donors, usedRecipients, score, minutes);
        }
    }
}