namespace OrganMacher.Algorithms.Matching
{
    public class MatchResult
    {
        public List<MatchPair> Pairs { get; set; } = new List<MatchPair>();
        public int TotalPriority { get; set; }
        public double TotalTransportMinutes { get; set; }
        public int NodesVisited { get; set; }
        public double ElapsedMs { get; set; }
    }
}