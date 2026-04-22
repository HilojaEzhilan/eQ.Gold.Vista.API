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
    public interface IProductGroupService
    {
        Task<ProductGroup> AddProductGroupAsync(ProductGroup newProductGroup, int userId);
        Task<List<ProductGroup>> GetAllProductGroupsAsync();
        Task<IEnumerable<ProductGroup>> GetProductGroupByIdAsync(int productGroupId);
        Task<ProductGroup> UpdateProductGroupAsync(int productGroupId, ProductGroup updatedProductGroup, int userId);
    }

    public class ProductGroupService : IProductGroupService
    {
        private readonly IProductGroupRepository _productGroupRepository;
        private readonly GoldVistaDbContext _db;

        public ProductGroupService(IProductGroupRepository productGroupRepository, GoldVistaDbContext db)
        {
            _productGroupRepository = productGroupRepository;
            _db = db;
        }

        public async Task<ProductGroup> AddProductGroupAsync(ProductGroup newProductGroup, int userId)
        {
            if (newProductGroup.ProductGroupId != 0)
            {
                throw new ArgumentException("Product group already has an ID!");
            }

            if (string.IsNullOrWhiteSpace(newProductGroup.ProductGroupName))
            {
                throw new ArgumentException("Product group name is required!");
            }

            var existingName = (await _productGroupRepository.GetByConditionAsync(pg =>
                pg.ProductGroupName == newProductGroup.ProductGroupName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Product group '{newProductGroup.ProductGroupName}' already exists!");
            }

            newProductGroup.ProductGroupCode = await GenerateNextProductGroupCodeAsync();
            newProductGroup.ProductGroupCreatedBy = userId;
            newProductGroup.ProductGroupCreatedOn = DateTime.UtcNow;

            var added = await _productGroupRepository.AddAsync(newProductGroup);
            if (added == null)
            {
                throw new ArgumentException("Product group was not added!");
            }

            return added;
        }

        private async Task<string> GenerateNextProductGroupCodeAsync()
        {
            const string prefix = "PG";

            var existingCodes = await _db.ProductGroups
                .AsNoTracking()
                .Select(pg => pg.ProductGroupCode)
                .Where(code => code != null && code.StartsWith(prefix))
                .ToListAsync();

            var maxNumber = 0;
            foreach (var code in existingCodes)
            {
                var numericPart = code![prefix.Length..];
                if (int.TryParse(numericPart, out var number) && number > maxNumber)
                {
                    maxNumber = number;
                }
            }

            var next = maxNumber + 1;
            var generatedCode = $"{prefix}{next:D3}";

            while (await _db.ProductGroups.AnyAsync(pg => pg.ProductGroupCode == generatedCode))
            {
                next++;
                generatedCode = $"{prefix}{next:D3}";
            }

            return generatedCode;
        }

        public async Task<List<ProductGroup>> GetAllProductGroupsAsync()
        {
            var groups = await _productGroupRepository.GetAllAsync();

            var activeGroups = groups?
                .Where(x => x.ProductGroupActive == true)
                .OrderBy(x => x.ProductGroupId)
                .ToList() ?? new List<ProductGroup>();

            await PopulateProductGroupImagePathsAsync(activeGroups);

            return activeGroups;
        }

        public async Task<IEnumerable<ProductGroup>> GetProductGroupByIdAsync(int productGroupId)
        {
            var entity = await _productGroupRepository.GetByIdAsync(productGroupId);
            if (entity == null)
            {
                return Enumerable.Empty<ProductGroup>();
            }

            var productGroups = new List<ProductGroup> { entity };
            await PopulateProductGroupImagePathsAsync(productGroups);

            return productGroups;
        }

        private async Task PopulateProductGroupImagePathsAsync(IList<ProductGroup> productGroups)
        {
            if (productGroups == null || productGroups.Count == 0)
            {
                return;
            }

            var groupIdSet = productGroups
                .Select(pg => pg.ProductGroupId)
                .ToHashSet();

            var images = await _db.ImageDetails
                .Where(i => i.RefType == ImageDetail.ProductGroupReferenceType
                    && groupIdSet.Contains(i.RefNo))
                .OrderByDescending(i => i.ImdId)
                .ToListAsync();

            var imageMap = images
                .GroupBy(i => i.RefNo)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ImagePath).FirstOrDefault());

            foreach (var group in productGroups)
            {
                if (imageMap.TryGetValue(group.ProductGroupId, out var imagePath))
                {
                    group.ProductImagePath = imagePath;
                }
            }
        }

        public async Task<ProductGroup> UpdateProductGroupAsync(int productGroupId, ProductGroup updatedProductGroup, int userId)
        {
            var existing = await _productGroupRepository.GetByIdAsync(productGroupId);
            if (existing == null)
            {
                throw new ArgumentException($"Product group with id {productGroupId} not found!");
            }

            if (!string.IsNullOrWhiteSpace(updatedProductGroup.ProductGroupCode) &&
                !string.Equals(existing.ProductGroupCode, updatedProductGroup.ProductGroupCode, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateCode = (await _productGroupRepository.GetByConditionAsync(pg =>
                    pg.ProductGroupCode == updatedProductGroup.ProductGroupCode)).FirstOrDefault();
                if (duplicateCode != null && duplicateCode.ProductGroupId != productGroupId)
                {
                    throw new ArgumentException($"Product group code '{updatedProductGroup.ProductGroupCode}' already exists!");
                }
                existing.ProductGroupCode = updatedProductGroup.ProductGroupCode;
            }

            if (!string.IsNullOrWhiteSpace(updatedProductGroup.ProductGroupName) &&
                !string.Equals(existing.ProductGroupName, updatedProductGroup.ProductGroupName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _productGroupRepository.GetByConditionAsync(pg =>
                    pg.ProductGroupName == updatedProductGroup.ProductGroupName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.ProductGroupId != productGroupId)
                {
                    throw new ArgumentException($"Product group '{updatedProductGroup.ProductGroupName}' already exists!");
                }
                existing.ProductGroupName = updatedProductGroup.ProductGroupName;
            }

            existing.ProductGroupShortName = updatedProductGroup.ProductGroupShortName;
            existing.ProductGroupDescription = updatedProductGroup.ProductGroupDescription;
            existing.ProductGroupDisplayOrder = updatedProductGroup.ProductGroupDisplayOrder;
            existing.ProductGroupActive = updatedProductGroup.ProductGroupActive;
            existing.ProductGroupModifiedBy = userId;
            existing.ProductGroupModifiedOn = DateTime.UtcNow;


            await _productGroupRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
