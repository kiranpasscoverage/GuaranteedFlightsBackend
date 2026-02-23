using amadeus.resources;
using Domain.DTO.Traveler;
using Domain.DTO.Travelers;
using Domain.FlightDb;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repository.Interface;

namespace Repository.Implementation
{
    public class TravelerRepository : ITravelerRepository
    {
        private readonly FlightDbContext _flightDbContext;
        private readonly ILogger<TravelerRepository> _logger;
        public TravelerRepository(ILogger<TravelerRepository> logger, FlightDbContext flightDbContext)
        {
            _logger = logger;
            _flightDbContext = flightDbContext;
        }

        /// <summary>
        /// Insert traveler data
        /// </summary>
        /// <param name="traveler"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<Guid> InsertTravelerData(TravelerElement traveler , Guid? userId)
        {
            try
            {
                Traveler travel = new Traveler();
                travel.FirstName=traveler.name.firstName;
                travel.LastName=traveler.name?.lastName ?? null;
                travel.phone = traveler.contact?.phones?.Select(x => x.number).FirstOrDefault();
                travel.AssociatedUserId=userId;
                travel.Dob = traveler.dateOfBirth ?? null;
                travel.Id=new Guid();
                travel.CreatedAt = DateTime.Now;
                travel.UpdatedAt=DateTime.Now;

                _flightDbContext.Travelers.Add(travel);
                _flightDbContext.SaveChanges();

                return travel.Id;
            }
            catch (Exception ex)
                    {
                _logger.LogError(ex, "There is an error encountered in the TravelerRepository while executing InsertTravelerData function.");

                return Guid.Empty;
            }
            }
        
        /// <summary>
        /// get traveler detail by assosiated id
        /// </summary>
        /// <param name="associatedId"></param>
        /// <returns></returns>
        public async Task<List<TravelerDTO>> GetTravelerByassociatedId(Guid? associatedId)
        {
            try
            {
             var travel=await _flightDbContext.Travelers.Where(x=>x.AssociatedUserId == associatedId).Select(y=>new TravelerDTO {
             FirstName=y.FirstName,
             LastName=y.LastName,
             AssociatedUserId=y.AssociatedUserId
             }).ToListAsync(); 

             return travel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the FlightOrdersRepository while executing InsertOrderData function.");
                return null;
            }
        }

        /// <summary>
        /// Getting associated travelers by primary traveler userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TravelersDTO>> GetTravelersByUserId(Guid userId)
        {
            try
            {
                return await _flightDbContext.Travelers
                    .Where(t => t.AssociatedUserId == userId)
                    .Select(t => new TravelersDTO
                    {
                        FirstName = t.FirstName,
                        LastName = t.LastName,
                        DOB = t.Dob,
                        Phone = t.phone
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("There is an error encountered in the TravelerRepository while executing GetTravelersByUserId function");

                return null;
            }
        }
    }
}
