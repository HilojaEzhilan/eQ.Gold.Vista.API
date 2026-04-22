using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eQ.Gold.Vista.API.Services
{
    public interface IProductService
    {
        Task<Product> AddProductAsync(Product newProduct, string userId);
        Task<List<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> GetProductByIdAsync(int productId);
        Task<IEnumerable<Product>> GetProductsByGroupIdAsync(int productGroupId);
        Task<Product> UpdateProductAsync(int productId, Product updatedProduct, string userId);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly GoldVistaDbContext _db;

        public ProductService(IProductRepository productRepository,GoldVistaDbContext db)
        {
            _productRepository = productRepository;
            _db = db;

        }

        public async Task<Product> AddProductAsync(Product newProduct, string userId)
        {
            if (newProduct.ProductId != 0)
            {
                throw new ArgumentException("Product already has an ID!");
            }

            if (string.IsNullOrWhiteSpace(newProduct.ProductCode))
            {
                throw new ArgumentException("Product code is required!");
            }

            if (string.IsNullOrWhiteSpace(newProduct.ProductName))
            {
                throw new ArgumentException("Product name is required!");
            }

            var existingCode = (await _productRepository.GetByConditionAsync(p =>
                p.ProductCode == newProduct.ProductCode)).FirstOrDefault();
            if (existingCode != null)
            {
                throw new ArgumentException($"Product code '{newProduct.ProductCode}' already exists!");
            }

            var existingName = (await _productRepository.GetByConditionAsync(p =>
                p.ProductName == newProduct.ProductName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Product '{newProduct.ProductName}' already exists!");
            }

            newProduct.ProductCreatedBy = userId;
            newProduct.ProductCreatedDate = DateTime.UtcNow;

            var added = await _productRepository.AddAsync(newProduct);
            if (added == null)
            {
                throw new ArgumentException("Product was not added!");
            }

            return added;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var list = await _productRepository.GetAllAsync();
            var products = list?.OrderByDescending(x => x.ProductId).ToList() ?? new List<Product>();

            await PopulateProductGroupNamesAsync(products);
            await PopulateProductImagePathsAsync(products);

            return products;
        }

        public async Task<IEnumerable<Product>> GetProductByIdAsync(int productId)
        {
            var entity = await _productRepository.GetByIdAsync(productId);
            if (entity == null)
            {
                return Enumerable.Empty<Product>();
            }

            var products = new List<Product> { entity };
            await PopulateProductGroupNamesAsync(products);
            await PopulateProductImagePathsAsync(products);

            return products;
        }

        public async Task<IEnumerable<Product>> GetProductsByGroupIdAsync(int productGroupId)
        {
            var products = await _productRepository
                .GetByConditionAsync(p => p.ProductGroupId == productGroupId);

            var productList = products?
                .OrderByDescending(x => x.ProductId)
                .ToList() ?? new List<Product>();
            await PopulateProductGroupNamesAsync(productList);
            await PopulateProductImagePathsAsync(productList);

            return productList;
        }

        private async Task PopulateProductGroupNamesAsync(IList<Product> products)
        {
            if (products == null || products.Count == 0)
            {
                return;
            }

            var productGroups = await _db.ProductGroups
                .Select(pg => new { pg.ProductGroupId, pg.ProductGroupName })
                .ToListAsync();

            var groupMap = productGroups.ToDictionary(pg => pg.ProductGroupId, pg => pg.ProductGroupName);

            foreach (var product in products)
            {
                if (product.ProductGroupId.HasValue &&
                    groupMap.TryGetValue(product.ProductGroupId.Value, out var groupName))
                {
                    product.ProductGroupName = groupName;
                }
            }
        }

        private async Task PopulateProductImagePathsAsync(IList<Product> products)
        {
            if (products == null || products.Count == 0)
            {
                return;
            }

            var productIds = products.Select(p => p.ProductId).Distinct().ToList();
            var productIdSet = productIds.ToHashSet();

            var images = await _db.ImageDetails
                .Where(i => i.RefType == ImageDetail.ProductReferenceType
                    && productIdSet.Contains(i.RefNo))
                .OrderByDescending(i => i.ImdId)
                .ToListAsync();

            var imageMap = images
                .GroupBy(i => i.RefNo)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .Select(x => x.ImagePath)
                        .FirstOrDefault());

            foreach (var product in products)
            {
                if (imageMap.TryGetValue(product.ProductId, out var imagePath))
                {
                    product.ProductImagePath = imagePath;
                }
            }
        }


        public async Task<Product> UpdateProductAsync(int productId, Product updatedProduct, string userId)
        {
            var existing = await _productRepository.GetByIdAsync(productId);
            if (existing == null)
            {
                throw new ArgumentException($"Product with id {productId} not found!");
            }

            if (!string.IsNullOrWhiteSpace(updatedProduct.ProductCode) &&
                !string.Equals(existing.ProductCode, updatedProduct.ProductCode, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateCode = (await _productRepository.GetByConditionAsync(p =>
                    p.ProductCode == updatedProduct.ProductCode)).FirstOrDefault();
                if (duplicateCode != null && duplicateCode.ProductId != productId)
                {
                    throw new ArgumentException($"Product code '{updatedProduct.ProductCode}' already exists!");
                }
                existing.ProductCode = updatedProduct.ProductCode;
            }

            if (!string.IsNullOrWhiteSpace(updatedProduct.ProductName) &&
                !string.Equals(existing.ProductName, updatedProduct.ProductName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _productRepository.GetByConditionAsync(p =>
                    p.ProductName == updatedProduct.ProductName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.ProductId != productId)
                {
                    throw new ArgumentException($"Product '{updatedProduct.ProductName}' already exists!");
                }
                existing.ProductName = updatedProduct.ProductName;
            }

            existing.ProductGroupId = updatedProduct.ProductGroupId;
            existing.ProductShortName = updatedProduct.ProductShortName;
            existing.ProductDescription = updatedProduct.ProductDescription;
            existing.ProductPricePerUnit = updatedProduct.ProductPricePerUnit;
            existing.ProductVATPerUnit = updatedProduct.ProductVATPerUnit;
            existing.ProductActive = updatedProduct.ProductActive;

            existing.ProductModifiedBy = userId;
            existing.ProductModifiedDate = DateTime.UtcNow;

            await _productRepository.UpdateAsync(existing);
            return existing;
        }
    }
}

 






























