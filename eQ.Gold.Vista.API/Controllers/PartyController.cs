using System;
using System.Text.Json;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    [ApiController]
    public class PartyController : BaseApiController
    {
        private readonly IPartyService _partyService;
        private readonly ILogger _logger;
        
        public PartyController(IPartyService partyService, ILoggerFactory loggerFactory)
        {
            _partyService = partyService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        [HttpPost("AddParty")]
        public async Task<ActionResult> AddParty([FromBody] Party party)
        {
            try
            {
                var added = await _partyService.AddParty(party);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party inserted successfully",
                    data = added
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding party");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("AddPartyWithImage")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> AddPartyWithImage([FromForm] string partyData, IFormFile? imageFile)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(partyData))
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Party data is required", data = null });
                }

                var party = JsonSerializer.Deserialize<Party>(partyData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (party == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Invalid party data", data = null });
                }

                var added = await _partyService.AddParty(party, imageFile);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party inserted successfully",
                    data = added
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding party with image");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdateParty")]
        public async Task<ActionResult> UpdateParty(int id, [FromBody] Party party)
        {
            try
            {
                var updated = await _partyService.UpdateParty(id, party);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party updated successfully",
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
                _logger.LogError(ex, "Error while updating party");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetByPartyId")]
        public async Task<ActionResult> GetByPartyId(int partyId)
        {
            try
            {
                var party = await _partyService.GetByPartyId(partyId);
                if (party == null)
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Party with id {partyId} not found", data = null });
                }

                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Party found",
                    data = party
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching party by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetAllParties")]
        public async Task<ActionResult> GetAllParties()
        {
            try
            {
                var parties = await _partyService.GetAllParties();
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Parties found",
                    data = parties
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching parties");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
