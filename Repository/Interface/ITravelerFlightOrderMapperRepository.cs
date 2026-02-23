namespace Repository.Interface
{
    public interface ITravelerFlightOrderMapperRepository
    {
    Task<Guid> InsertTravelerMapperData(Guid? travelerId, Guid flightOrderId, Guid? userId);
    }
}
