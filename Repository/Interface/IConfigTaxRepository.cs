using Domain.DTO.Taxes;
using Domain.Model;

namespace Repository.Interface
{
    public interface IConfigTaxRepository
    {
        /// <summary>
        /// Get all the Configtaxes
        /// data 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ConfigTax>> GetAllAsync();
        /// <summary>
        /// Get the details of the
        /// configtax by the id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ConfigTax> GetByIdAsync(Guid id);
        /// <summary>
        /// Add the new details
        /// of the configtax
        /// </summary>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        Task<ConfigTax> AddAsync(ConfigTaxDTO configTaxDto);
        /// <summary>
        /// Update the details
        /// by the given id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        Task<ConfigTax> UpdateAsync(Guid id, ConfigTaxDTO configTaxDto);
        /// <summary>
        /// Delete the details
        /// by the given id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// calculate tax present in table for given amount 
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>CalculateTaxForAmount
        Task<(List<CalculateResponse> taxes, decimal totalAmount)> CalculateTaxForAmount(decimal amount);
    }
}
