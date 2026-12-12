using OrganMatcher.Models;

namespace OrganMacher.Algorithms.Matching
{
    public interface IMatchingAlgorithm
    {
        MatchResult Match(List<Donor> donors, List<Recipient> recipients);
    }
}