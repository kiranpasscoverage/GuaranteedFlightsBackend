using amadeus.resources;
using Domain.DTO.AirLines;
using Domain.Model;

namespace Repository.Interface
{
    public interface IAirLinesMastersRepository
    {
        /// <summary>
        /// Retrieve airline details using the airline code.
        /// </summary>
        /// <param name="airLineCode"></param>
        /// <returns></returns>
        List<AirLinesDTO> SearchByAirlineCode(string airLineCode);

        /// <summary>
        /// Insert airline details using the airline code.
        /// </summary>
        /// <param name="airline"></param>
        void InsertAirlineDetails(Airline[] airline);

        /// <summary>
        /// Insert City details using the City code.
        /// </summary>
        /// <param name="locations"></param>
        void InsertCityDetails(Location[] locations);

        /// <summary>
        /// search by city code
        /// </summary>
        /// <param name="cityCode"></param>
        /// <returns></returns>
        List<CityDTO> SearchByCityCode(string cityCode);

        /// <summary>
        /// get all data at once from database for airlines names
        /// </summary>
        /// <returns></returns>
        public IEnumerable<AirLinesMaster> GetAll();
    }
}
