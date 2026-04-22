using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using eQ.Gold.Vista.API.Data;


namespace eQ.Gold.Vista.API.Controllers
{ 
    [ApiController]
    public class ProductController : BaseApiController
    {
        private const string StorageRootPath = @"D:\Eqgoldvista";
        private readonly ILogger _logger;
        private readonly IProductService _productService;
        private readonly GoldVistaDbContext _dbContext;

        public ProductController(
            IProductService productService,
            GoldVistaDbContext dbContext,
            ILoggerFactory loggerFactory)
        {
            _productService = productService;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddProduct")]
        public async Task<ActionResult> AddProduct([FromForm] Product product, IFormFile? imageFile = null)
        {
            try
            {
                if (product == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Product data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                string logUserId = loggedInUserId.ToString();
                var added = await _productService.AddProductAsync(product, logUserId);

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imagePath = await SaveImageAsync(imageFile, "Product", added.ProductId);

                    var imageDetail = new ImageDetail
                    {
                        RefNo = added.ProductId,
                        RefType = ImageDetail.ProductReferenceType,
                        ImagePath = imagePath,
                        Format = Path.GetExtension(imageFile.FileName),
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTime.UtcNow
                    };

                    await _dbContext.ImageDetails.AddAsync(imageDetail);
                    await _dbContext.SaveChangesAsync();
                    added.ProductImagePath = imagePath;
                }

                return Ok(new { success = "true", message = "Product inserted successfully", data = added });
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
                _logger.LogError(ex, "Error while adding product");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
        private async Task<string> SaveImageAsync(IFormFile imageFile, string moduleName, int entityId)
        {
            var folderName = moduleName == "Product" ? "Products" : moduleName;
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

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(new { success = "true", message = "Products found", data = products });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching products");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetProductById")]
        public async Task<ActionResult> GetProductById(int productId)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (!product.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Product with id {productId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Product found", data = product });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching product by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetProductByGroupId")]
        public async Task<ActionResult> GetProductByGroupId(int productgroupId)
        {
            try
            {
                var products = await _productService.GetProductsByGroupIdAsync(productgroupId);
                if (!products.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"No products found for group id {productgroupId}", data = null });
                }

                return Ok(new { success = "true", message = "Products found", data = products });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching products by group id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetNextProductCode")]
        public async Task<ActionResult> GetNextProductCode(int productGroupId)
        {
            try
            {
                var productGroup = await _dbContext.ProductGroups
                    .AsNoTracking()
                    .FirstOrDefaultAsync(pg => pg.ProductGroupId == productGroupId);

                if (productGroup == null)
                {
                    return NotFound(new ApiResponse
                    {
                        status = "Error",
                        message = $"Product group with id {productGroupId} not found",
                        data = null
                    });
                }

                var prefix = !string.IsNullOrWhiteSpace(productGroup.ProductGroupShortName)
                    ? productGroup.ProductGroupShortName!.Trim().ToUpperInvariant()
                    : productGroup.ProductGroupCode.Trim().ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(prefix))
                {
                    return BadRequest(new ApiResponse
                    {
                        status = "Error",
                        message = "Product group prefix is empty. Configure ProductGroupShortName or ProductGroupCode.",
                        data = null
                    });
                }

                var codePrefix = $"{prefix}-";
                var existingCodes = await _dbContext.Products
                    .AsNoTracking()
                    .Where(p => p.ProductGroupId == productGroupId
                        && p.ProductCode != null)
                    .Select(p => p.ProductCode!)
                    .ToListAsync();

                var maxNumber = 0;
                var prefixFromExistingCode = string.Empty;
                foreach (var code in existingCodes)
                {
                    var trimmedCode = code.Trim();
                    if (string.IsNullOrWhiteSpace(trimmedCode))
                    {
                        continue;
                    }

                    var match = Regex.Match(trimmedCode, @"(\d+)$");
                    if (!match.Success || !int.TryParse(match.Groups[1].Value, out var number))
                    {
                        continue;
                    }

                    if (number > maxNumber)
                    {
                        maxNumber = number;

                        var prefixPart = trimmedCode[..match.Index].TrimEnd('-');
                        if (!string.IsNullOrWhiteSpace(prefixPart))
                        {
                            prefixFromExistingCode = prefixPart.ToUpperInvariant();
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(prefixFromExistingCode))
                {
                    prefix = prefixFromExistingCode;
                }

                var nextCode = $"{prefix}-{(maxNumber + 1):D3}";

                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Next product code generated successfully",
                    data = nextCode
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating next product code");
                return StatusCode(500, new ApiResponse
                {
                    status = "Error",
                    message = "An error occurred while processing your request.",
                    data = null
                });
            }
        }

        [HttpPost("UpdateProduct")]
        public async Task<ActionResult> UpdateProduct(int id, [FromForm] Product product, IFormFile? imageFile = null)
        {
            try
            {
                if (product == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Product data cannot be null", data = null });
                }

                var existing = await _productService.GetProductByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Product with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                string logUserId = loggedInUserId.ToString();
                var updated = await _productService.UpdateProductAsync(id, product, logUserId);

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imagePath = await SaveImageAsync(imageFile, "Product", id);
                    var existingImage = await _dbContext.ImageDetails
                        .Where(x => x.RefNo == id && x.RefType == ImageDetail.ProductReferenceType)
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
                            RefType = ImageDetail.ProductReferenceType,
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

                return Ok(new { success = "true", message = "Product updated successfully", data = updated });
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
                _logger.LogError(ex, "Error while updating product");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
