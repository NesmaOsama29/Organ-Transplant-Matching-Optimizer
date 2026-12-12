using OrganMacher.Data;

namespace OrganMacher.Algorithms.Routing
{
    public class UcsAlgorithm : IRoutingAlgorithm
    {
        private readonly Dictionary<int, List<(int Neighbor, double Distance, double Minutes)>> _graph
            = new Dictionary<int, List<(int Neighbor, double Distance, double Minutes)>>();

        public UcsAlgorithm()
        {
            foreach (var h in SeedData.Hospitals)
            {
                _graph[h.Id] = new List<(int, double, double)>();
            }

            foreach (var r in SeedData.Roads)
            {
                _graph[r.FromHospitalId].Add((r.ToHospitalId, r.Distance, r.TravelTimeMinutes));
                _graph[r.ToHospitalId].Add((r.FromHospitalId, r.Distance, r.TravelTimeMinutes));
            }
        }
        public RouteResult FindRoute(int fromHospitalId, int toHospitalId)
        {
            // Measure how long the algorithm itself takes (used later to compare UCS vs A*)
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            int nodesVisited = 0;

            // Priority queue: always returns the hospital with the LOWEST cost so far
            var queue = new PriorityQueue<int, double>();

            // Best (lowest) travel time found so far for each hospital
            var bestCost = new Dictionary<int, double>();
            // Distance along that same best route (just for reporting)
            var bestDistance = new Dictionary<int, double>();
            // For each hospital, which hospital we came from (used to rebuild the path)
            var previous = new Dictionary<int, int>();

            // Start node costs nothing to reach
            bestCost[fromHospitalId] = 0;
            bestDistance[fromHospitalId] = 0;
            queue.Enqueue(fromHospitalId, 0);

            bool found = false;

            while (queue.Count > 0)
            {
                // Take the cheapest hospital not yet expanded
                queue.TryDequeue(out int current, out double currentCost);

                // Stale entry: we already found a cheaper way to this hospital, skip it
                if (currentCost > bestCost[current]) continue;

                nodesVisited++;

                // Goal reached: because UCS always expands the cheapest node first,
                // the first time we pop the goal is guaranteed to be the cheapest route
                if (current == toHospitalId)
                {
                    found = true;
                    break;
                }

                // Look at every neighbor of the current hospital
                foreach (var (neighbor, distance, minutes) in _graph[current])
                {
                    // Cost to reach the neighbor through the current hospital
                    double newCost = bestCost[current] + minutes;

                    // Update only if this is the first time we see the neighbor,
                    // or we found a cheaper way to reach it
                    if (!bestCost.ContainsKey(neighbor) || newCost < bestCost[neighbor])
                    {
                        bestCost[neighbor] = newCost;
                        bestDistance[neighbor] = bestDistance[current] + distance;
                        previous[neighbor] = current;
                        queue.Enqueue(neighbor, newCost);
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
                // Rebuild the path by walking backwards from the goal to the start
                var path = new List<int>();
                int node = toHospitalId;
                path.Add(node);
                while (node != fromHospitalId)
                {
                    node = previous[node];
                    path.Add(node);
                }
                // We built it goal -> start, so flip it to start -> goal
                path.Reverse();

                result.Path = path;
                result.TotalMinutes = bestCost[toHospitalId];
                result.TotalDistance = bestDistance[toHospitalId];
            }

            return result;
        }
    }
}