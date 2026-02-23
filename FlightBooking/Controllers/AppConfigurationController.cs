using Domain.DTO.Response;
using Domain.DTO.Settings;
using Domain.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using System;
using System.Threading.Tasks;

namespace FlightBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppConfigurationController : ControllerBase
    {
        private readonly IAppConfigurationService _appConfigurationService;
        private readonly ILogger<AppConfigurationController> _logger;

        public AppConfigurationController(
            IAppConfigurationService appConfigurationService,
            ILogger<AppConfigurationController> logger)
        {
            _appConfigurationService = appConfigurationService;
            _logger = logger;
        }

        /// <summary>
        /// Get all application configuration settings
        /// </summary>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetAllAppConfigurations")]
        public async Task<ResponseModel> GetAllAppConfigurations()
        {
            try
            {
                var appConfigurations = await _appConfigurationService.GetAllAsync();

                if (appConfigurations != null)
                {
                    return new ResponseModel
                    {
                        Data = appConfigurations,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configurations fetched successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "Failed to fetch app configurations"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the GetAllAppConfigurations function.");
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
        /// Get app configuration by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetAppConfigurationById/{id}")]
        public async Task<ResponseModel> GetAppConfigurationById(Guid id)
        {
            try
            {
                var appConfiguration = await _appConfigurationService.GetByIdAsync(id);
                if (appConfiguration != null)
                {
                    return new ResponseModel
                    {
                        Data = appConfiguration,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configuration fetched successfully by given Id"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No app configuration found with the given id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the GetAppConfigurationById function.");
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
        /// Get app configurations by section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetAppConfigurationsBySection/{section}")]
        public async Task<ResponseModel> GetAppConfigurationsBySection(string section)
        {
            try
            {
                var appConfigurations = await _appConfigurationService.GetBySectionAsync(section);
                if (appConfigurations != null)
                {
                    return new ResponseModel
                    {
                        Data = appConfigurations,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configurations fetched successfully for the given section"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No app configurations found for the given section"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the GetAppConfigurationsBySection function.");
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
        /// Get app configuration by key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Supervisor")]
        [HttpGet("GetAppConfigurationByKey/{key}")]
        public async Task<ResponseModel> GetAppConfigurationByKey(string key)
        {
            try
            {
                var appConfiguration = await _appConfigurationService.GetByKeyAsync(key);
                if (appConfiguration != null)
                {
                    return new ResponseModel
                    {
                        Data = appConfiguration,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configuration fetched successfully for the given key"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "No app configuration found for the given key"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the GetAppConfigurationByKey function.");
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
        /// Create new app configuration
        /// </summary>
        /// <param name="appConfigurationDto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost("CreateAppConfiguration")]
        public async Task<ResponseModel> CreateAppConfiguration([FromBody] AppConfigurationDTO appConfigurationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 400,
                        Message = "Invalid model state"
                    };
                }

                var createdAppConfiguration = await _appConfigurationService.AddAsync(appConfigurationDto);
                if (createdAppConfiguration != null)
                {
                    return new ResponseModel
                    {
                        Data = createdAppConfiguration,
                        Status = Status.Success,
                        StatusCode = 201,
                        Message = "App configuration created successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 409,
                        Message = "Failed to create app configuration"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the CreateAppConfiguration function.");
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
        /// Update app configuration by ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="appConfigurationDto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("UpdateAppConfiguration/{id}")]
        public async Task<ResponseModel> UpdateAppConfiguration(Guid id, [FromBody] AppConfigurationDTO appConfigurationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 400,
                        Message = "Invalid model state"
                    };
                }

                var updatedAppConfiguration = await _appConfigurationService.UpdateAsync(id, appConfigurationDto);
                if (updatedAppConfiguration != null)
                {
                    return new ResponseModel
                    {
                        Data = updatedAppConfiguration,
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configuration updated successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Data = null,
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "App configuration not found with the given id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the UpdateAppConfiguration function.");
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
        /// Delete app configuration by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("DeleteAppConfiguration/{id}")]
        public async Task<ResponseModel> DeleteAppConfiguration(Guid id)
        {
            try
            {
                var success = await _appConfigurationService.DeleteAsync(id);
                if (success)
                {
                    return new ResponseModel
                    {
                        Status = Status.Success,
                        StatusCode = 200,
                        Message = "App configuration deleted successfully"
                    };
                }
                else
                {
                    return new ResponseModel
                    {
                        Status = Status.Error,
                        StatusCode = 404,
                        Message = "App configuration not found with the given id"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the AppConfigurationController while executing the DeleteAppConfiguration function.");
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