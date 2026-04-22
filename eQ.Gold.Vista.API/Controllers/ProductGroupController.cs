using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using eQ.Gold.Vista.API.Data;

namespace eQ.Gold.Vista.API.Controllers
{
   

    [ApiController]
    public class ProductGroupController : BaseApiController
    {
        private const string StorageRootPath = @"D:\Eqgoldvista";
        private readonly ILogger _logger;
        private readonly IProductGroupService _productGroupService;
        private readonly GoldVistaDbContext _dbContext;

        public ProductGroupController(
            IProductGroupService productGroupService,
            GoldVistaDbContext dbContext,
            ILoggerFactory loggerFactory)
        {
            _productGroupService = productGroupService;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddProductGroup")]
        public async Task<ActionResult> AddProductGroup([FromForm] ProductGroup productGroup, IFormFile? imageFile = null)
        {
            try
            {
                if (productGroup == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Product group data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var added = await _productGroupService.AddProductGroupAsync(productGroup, loggedInUserId);

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imagePath = await SaveImageAsync(imageFile, "ProductGroup", added.ProductGroupId);

                    var imageDetail = new ImageDetail
                    {
                        RefNo = added.ProductGroupId,
                        RefType = ImageDetail.ProductGroupReferenceType,
                        ImagePath = imagePath,
                        Format = Path.GetExtension(imageFile.FileName),
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTime.UtcNow
                    };

                    await _dbContext.ImageDetails.AddAsync(imageDetail);
                    await _dbContext.SaveChangesAsync();
                    added.ProductImagePath = imagePath;
                }

                return Ok(new { success = "true", message = "Product group inserted successfully", data = added });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding product group");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile, string moduleName, int entityId)
        {
            var folderName = moduleName == "ProductGroup" ? "ProductGroups" : moduleName;
            var relativeFolder = Path.Combine("uploads", folderName, entityId.ToString());
            var folderRoot = Path.Combine(StorageRootPath, relativeFolder);
            Directory.CreateDirectory(folderRoot);

            var extension = Path.GetExtension(imageFile.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var physicalPath = Path.Combine(folderRoot, fileName);

            await using var stream = new FileStream(physicalPath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return Path.Combine(relativeFolder, fileName).Replace("\\", "/");
        }

        [HttpGet("GetAllProductGroups")]
        public async Task<ActionResult> GetAllProductGroups()
        {
            try
            {
                var productGroups = await _productGroupService.GetAllProductGroupsAsync();
                return Ok(new { success = "true", message = "Product groups found", data = productGroups });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching product groups");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetProductGroupById")]
        public async Task<ActionResult> GetProductGroupById(int productGroupId)
        {
            try
            {
                var productGroup = await _productGroupService.GetProductGroupByIdAsync(productGroupId);
                if (!productGroup.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Product group with id {productGroupId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Product group found", data = productGroup });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching product group by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
 
        [HttpPost("UpdateProductGroup")]
        public async Task<ActionResult> UpdateProductGroup(int id, [FromForm] ProductGroup productGroup, IFormFile? imageFile = null)
        {
            try
            {
                if (productGroup == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Product group data cannot be null", data = null });
                }

                var existing = await _productGroupService.GetProductGroupByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Product group with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var updated = await _productGroupService.UpdateProductGroupAsync(id, productGroup, loggedInUserId);

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imagePath = await SaveImageAsync(imageFile, "ProductGroup", id);
                    var existingImage = await _dbContext.ImageDetails
                        .Where(x => x.RefNo == id && x.RefType == ImageDetail.ProductGroupReferenceType)
                        .OrderByDescending(x => x.ImdId)
                        .FirstOrDefaultAsync();

                    if (existingImage != null)
                    {
                        existingImage.ImagePath = imagePath;
                        existingImage.Format = Path.GetExtension(imageFile.FileName);
                    }
                    else
                    {
                        var imageDetail = new ImageDetail
                        {
                            RefNo = id,
                            RefType = ImageDetail.ProductGroupReferenceType,
                            ImagePath = imagePath,
                            Format = Path.GetExtension(imageFile.FileName),
                            CreatedBy = loggedInUserId,
                            CreatedOn = DateTime.UtcNow
                        };
                        await _dbContext.ImageDetails.AddAsync(imageDetail);
                    }

                    await _dbContext.SaveChangesAsync();
                    updated.ProductImagePath = imagePath;
                }

                return Ok(new { success = "true", message = "Product group updated successfully", data = updated });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating product group");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
