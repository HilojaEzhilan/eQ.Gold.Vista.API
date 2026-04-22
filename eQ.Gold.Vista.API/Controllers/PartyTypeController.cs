using System;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    [ApiController]
    public class PartyTypeController : BaseApiController
    {
        private readonly IPartyTypeService _partyTypeService;
        private readonly ILogger _logger;

        public PartyTypeController(IPartyTypeService partyTypeService, ILoggerFactory loggerFactory)
        {
            _partyTypeService = partyTypeService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        [HttpPost("AddPartyType")]
        public async Task<ActionResult> AddPartyType([FromBody] PartyType partyType)
        {
            try
            {
                if (partyType == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "PartyType data cannot be null", data = null });
                }

                var added = await _partyTypeService.AddPartyTypeAsync(partyType);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party type inserted successfully",
                    data = added
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding party type");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetllPartyType")]
        public async Task<ActionResult> GetAllPartyType()
        {
            try
            {
                var partyTypes = await _partyTypeService.GetAllPartyTypeAsync();
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party types found",
                    data = partyTypes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching party types");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetPartyTypeById")]
        public async Task<ActionResult> GetPartyTypeById(int partyTypeId)
        {
            try
            {
                var partyType = await _partyTypeService.GetPartyTypeByIdAsync(partyTypeId);
                if (!partyType.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Party type with id {partyTypeId} not found", data = null });
                }

                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party type found",
                    data = partyType
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching party type by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdatePartyType")]
        public async Task<ActionResult> UpdatePartyType(int id, [FromBody] PartyType partyType)
        {
            try
            {
                if (partyType == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "PartyType data cannot be null", data = null });
                }

                var updated = await _partyTypeService.UpdatePartyTypeAsync(id, partyType);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party type updated successfully",
                    data = updated
                });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating party type");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
