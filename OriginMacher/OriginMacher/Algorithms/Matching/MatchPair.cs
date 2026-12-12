namespace OrganMacher.Algorithms.Matching
{
    public class MatchPair
    {
        public int DonorId { get; set; }
        public string DonorName { get; set; } = "";
        public int RecipientId { get; set; }
        public string RecipientName { get; set; } = "";
        public int PriorityScore { get; set; }
        public double TransportMinutes { get; set; }
        public List<int> Path { get; set; } = new List<int>();
    }
}