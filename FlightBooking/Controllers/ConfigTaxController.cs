using Domain.DTO.Response;
using Domain.DTO.Taxes;
using Domain.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Interface;

namespace FlightBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigTaxController : ControllerBase
    {
        private readonly IConfigTaxRepository _taxRepository;
        private readonly ILogger<ConfigTaxController> _logger;
        public ConfigTaxController(IConfigTaxRepository taxRepository, ILogger<ConfigTaxController> logger)
        {
            _taxRepository = taxRepository;
            _logger = logger;
        }

        /// <summary>
        /// getting the all records of the configtaxes
        /// </summary>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetAllConfigTaxes")]
        public async Task<ResponseModel> GetConfigTaxes()
        {
            try
            {
                var configTaxes = await _taxRepository.GetAllAsync();

                if (configTaxes != null)
                {
                    return new ResponseModel
                    {
                        Data = configTaxes,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "ConfigTaxes fetched successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Failed in fetching ConfigTaxes"
                    };

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the GetConfigTaxes function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 404,
                    Message = "Internal server error."
                };
            }
        }
        /// <summary>
        /// Get the tax details by the id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetConfigTaxById/{id}")]
        public async Task<ResponseModel> GetConfigTax(Guid id)
        {
            try
            {
                var configTax = await _taxRepository.GetByIdAsync(id);
                if (configTax != null)
                {
                    return new ResponseModel
                    {
                        Data = configTax,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "ConfigTaxe fetched successfully by given Id"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No data found behalf of this given id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the GetConfigTax function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error."
                };
            }
        }
        /// <summary>
        /// Adds new records in the
        /// data table of configtax
        /// </summary>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpPost("CreateConfigTax")]
        public async Task<ResponseModel> CreateConfigTax(ConfigTaxDTO configTaxDto)
        {
            try
            {
                var createdConfigTax = await _taxRepository.AddAsync(configTaxDto);
                if (createdConfigTax != null)
                {
                    return new ResponseModel
                    {
                        Data = createdConfigTax,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "ConfigTax Added successfully "
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 409,
                        Message = "ConfigName is already exist"
                    };

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the CreateConfigTax function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error."
                };
            }
        }

        /// <summary>
        /// Updating the data 
        /// by given id in the
        /// records of the Configtaxes
        /// </summary>
        /// <param name="id"></param>
        /// <param name="configTaxDto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpPut("UpdateConfigTax/{id}")]
        public async Task<ResponseModel> UpdateConfigTax(Guid id, ConfigTaxDTO configTaxDto)
        {
            try
            {
                var updatedConfigTax = await _taxRepository.UpdateAsync(id, configTaxDto);
                if (updatedConfigTax != null)
                {
                    return new ResponseModel
                    {
                        Data = updatedConfigTax,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "ConfigTax Updated successfully "
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Error while updating data in the configtax & please check id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the UpdateConfigTax function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error."
                };
            }
        }
        /// <summary>
        /// Delete the record bt 
        /// the given id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpDelete("DeleteConfigTax/{id}")]
        public async Task<ResponseModel> DeleteConfigTax(Guid id)
        {
            try
            {
                var success = await _taxRepository.DeleteAsync(id);
                if (!success)
                {
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "ConfigTax for given id deleted successfully "
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Error while deleting data in the configtax & please check id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the deleteConfigTax function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error."
                };
            }
        }

        /// <summary>
        /// Get the tax details by the id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetCalculatedTax")]
        public async Task<ResponseModel> GetCalculatedTax(decimal amount)
        {
            try
            {
                var configTax = await _taxRepository.CalculateTaxForAmount(amount);
                if (configTax.totalAmount != null)
                {
                    return new ResponseModel
                    {
                        Data = configTax,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "calculated tax fetched successfully for given amount"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No Tax Calculated For Given Amount"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the ConfigTaxController while executing the GetCalculatedTax function.");
                return new ResponseModel
                {
                    Data = null,
                    Status = Status.Error,
                    StatusCode = 500,
                    Message = "Internal server error."
                };
            }
        }

    }
}
