namespace OrganMacher.Algorithms.Routing
{
    public interface IRoutingAlgorithm
    {
        RouteResult FindRoute(int fromHospitalId, int toHospitalId);
    }
}
