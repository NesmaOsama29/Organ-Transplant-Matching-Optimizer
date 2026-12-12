namespace OrganMacher.Algorithms.Routing
{
    public class RouteResult
    {

        public List<int> Path { get; set; } = new List<int>();
        public bool Found { get; set; }
        public double TotalDistance { get; set; }
        public double TotalMinutes {  get; set; }

        public int NodesVisited {  get; set; }
        public double ElapsedMs { get; set; }    
    }
}
