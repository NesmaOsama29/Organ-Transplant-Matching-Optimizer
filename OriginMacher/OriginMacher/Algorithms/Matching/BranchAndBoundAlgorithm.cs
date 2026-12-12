using OrganMacher.Algorithms.Routing;
using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public class BranchAndBoundAlgorithm : IMatchingAlgorithm
    {
        private readonly IRoutingAlgorithm _router;

        private List<MatchPair> _candidates = new List<MatchPair>();
        private List<MatchPair> _current = new List<MatchPair>();
        private List<MatchPair> _best = new List<MatchPair>();
        private int _bestScore;
        private double _bestMinutes;
        private int _nodes;

        // bestRemaining[i] = the most priority donors i..end could still add
        // (each donor contributes at most its best candidate's priority)
        private int[] _bestRemaining = Array.Empty<int>();

        public BranchAndBoundAlgorithm(IRoutingAlgorithm router)
        {
            _router = router;
        }

        public MatchResult Match(List<Donor> donors, List<Recipient> recipients)
        {
            // Prepare valid pairs BEFORE the timer, so we measure only the search
            _candidates = CandidateBuilder.Build(donors, recipients, _router);

            // Optimistic upper bound for the future: sum of each remaining donor's best priority
            _bestRemaining = new int[donors.Count + 1];
            for (int i = donors.Count - 1; i >= 0; i--)
            {
                var options = _candidates.Where(c => c.DonorId == donors[i].Id).ToList();
                int top = options.Count > 0 ? options.Max(c => c.PriorityScore) : 0;
                _bestRemaining[i] = _bestRemaining[i + 1] + top;
            }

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

        private void Search(int donorIndex, List<Donor> donors, HashSet<int> usedRecipients, int score, double minutes)
        {
            _nodes++;

            // BOUND: even in the best case, can this branch beat the best solution so far?
            // "<" (not "<=") keeps ties alive, because ties are broken by transport minutes.
            if (score + _bestRemaining[donorIndex] < _bestScore) return;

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

            foreach (var pair in _candidates.Where(c => c.DonorId == donor.Id))
            {
                if (usedRecipients.Contains(pair.RecipientId)) continue;

                usedRecipients.Add(pair.RecipientId);
                _current.Add(pair);

                Search(donorIndex + 1, donors, usedRecipients, score + pair.PriorityScore, minutes + pair.TransportMinutes);

                _current.RemoveAt(_current.Count - 1);
                usedRecipients.Remove(pair.RecipientId);
            }

            // Option: this donor's organ is not allocated
            Search(donorIndex + 1, donors, usedRecipients, score, minutes);
        }
    }
}
