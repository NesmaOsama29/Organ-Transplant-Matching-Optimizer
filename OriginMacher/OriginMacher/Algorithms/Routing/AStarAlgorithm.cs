using OrganMacher.Data;

namespace OrganMacher.Algorithms.Routing
{
    public class AStarAlgorithm : IRoutingAlgorithm
    {
        private readonly Dictionary<int, List<(int Neighbor, double Distance, double Minutes)>> _graph
            = new Dictionary<int, List<(int Neighbor, double Distance, double Minutes)>>();

        // Straight-line distance is in map units, but g is in minutes.
        // This factor converts units -> minutes. It is the smallest
        // (minutes / straight-line distance) ratio over all roads, so the
        // heuristic never overestimates and A* stays optimal.
        private readonly double _minutesPerUnit;

        public AStarAlgorithm()
        {
            foreach (var h in SeedData.Hospitals)
                _graph[h.Id] = new List<(int, double, double)>();

            _minutesPerUnit = double.MaxValue;

            foreach (var r in SeedData.Roads)
            {
                _graph[r.FromHospitalId].Add((r.ToHospitalId, r.Distance, r.TravelTimeMinutes));
                _graph[r.ToHospitalId].Add((r.FromHospitalId, r.Distance, r.TravelTimeMinutes));

                double straight = StraightLine(r.FromHospitalId, r.ToHospitalId);
                double ratio = r.TravelTimeMinutes / straight;
                if (ratio < _minutesPerUnit) _minutesPerUnit = ratio;
            }
        }

        // Straight-line distance between two hospitals using X and Y
        private static double StraightLine(int a, int b)
        {
            var ha = SeedData.Hospitals.First(h => h.Id == a);
            var hb = SeedData.Hospitals.First(h => h.Id == b);
            double dx = ha.X - hb.X;
            double dy = ha.Y - hb.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        // Heuristic h(n): estimated minutes left from hospital n to the goal
        private double Heuristic(int node, int goal)
        {
            return StraightLine(node, goal) * _minutesPerUnit;
        }

        public RouteResult FindRoute(int fromHospitalId, int toHospitalId)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            int nodesVisited = 0;

            // Queue priority is now f = g + h (UCS used only g)
            var queue = new PriorityQueue<int, double>();

            var bestCost = new Dictionary<int, double>();      // g(n)
            var bestDistance = new Dictionary<int, double>();
            var previous = new Dictionary<int, int>();
            var closed = new HashSet<int>();                   // already expanded

            bestCost[fromHospitalId] = 0;
            bestDistance[fromHospitalId] = 0;
            queue.Enqueue(fromHospitalId, Heuristic(fromHospitalId, toHospitalId));

            bool found = false;

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                // Stale entry: this hospital was already expanded with its best cost
                if (!closed.Add(current)) continue;

                nodesVisited++;

                // Goal popped: with an admissible heuristic this is the cheapest route
                if (current == toHospitalId)
                {
                    found = true;
                    break;
                }

                foreach (var (neighbor, distance, minutes) in _graph[current])
                {
                    double newCost = bestCost[current] + minutes;

                    if (!bestCost.ContainsKey(neighbor) || newCost < bestCost[neighbor])
                    {
                        bestCost[neighbor] = newCost;
                        bestDistance[neighbor] = bestDistance[current] + distance;
                        previous[neighbor] = current;

                        // f(n) = g(n) + h(n)
                        queue.Enqueue(neighbor, newCost + Heuristic(neighbor, toHospitalId));
                    }
                }
            }

            stopwatch.Stop();

            var result = new RouteResult
            {
                NodesVisited = nodesVisited,
                ElapsedMs = stopwatch.Elapsed.TotalMilliseconds,
                Found = found
            };

            if (found)
            {
                var path = new List<int>();
                int node = toHospitalId;
                path.Add(node);
                while (node != fromHospitalId)
                {
                    node = previous[node];
                    path.Add(node);
                }
                path.Reverse();

                result.Path = path;
                result.TotalMinutes = bestCost[toHospitalId];
                result.TotalDistance = bestDistance[toHospitalId];
            }

            return result;
        }
    }
}