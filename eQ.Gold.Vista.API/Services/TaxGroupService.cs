using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface ITaxGroupService
    {
        Task<TaxGroup> AddTaxGroupAsync(TaxGroup newTaxGroup, int userId);
        Task<List<TaxGroup>> GetAllTaxGroupsAsync();
        Task<IEnumerable<TaxGroup>> GetTaxGroupByIdAsync(int taxGroupId);
        Task<TaxGroup> UpdateTaxGroupAsync(int taxGroupId, TaxGroup updatedTaxGroup, int userId);
    }

    public class TaxGroupService : ITaxGroupService
    {
        private readonly ITaxGroupRepository _taxGroupRepository;

        public TaxGroupService(ITaxGroupRepository taxGroupRepository)
        {
            _taxGroupRepository = taxGroupRepository;
        }

        public async Task<TaxGroup> AddTaxGroupAsync(TaxGroup newTaxGroup, int userId)
        {
            if (newTaxGroup.TxgId != 0)
            {
                throw new ArgumentException("Tax group already has an ID!");
            }

            if (string.IsNullOrWhiteSpace(newTaxGroup.TxgName))
            {
                throw new ArgumentException("Tax group name is required!");
            }

            var existingName = (await _taxGroupRepository.GetByConditionAsync(x =>
                x.TxgName == newTaxGroup.TxgName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Tax group '{newTaxGroup.TxgName}' already exists!");
            }

            newTaxGroup.TxgUniqueIdentifier = newTaxGroup.TxgUniqueIdentifier == Guid.Empty ? Guid.NewGuid() : newTaxGroup.TxgUniqueIdentifier;
            newTaxGroup.TxgDataGroupId = newTaxGroup.TxgDataGroupId == Guid.Empty ? Guid.NewGuid() : newTaxGroup.TxgDataGroupId;
            newTaxGroup.TxgCreatedBy = userId;
            newTaxGroup.TxgCreatedOn = DateTime.UtcNow;
            newTaxGroup.TxgModifiedBy = null;
            newTaxGroup.TxgModifiedOn = null;

            var added = await _taxGroupRepository.AddAsync(newTaxGroup);
            if (added == null)
            {
                throw new ArgumentException("Tax group was not added!");
            }

            return added;
        }

        public async Task<List<TaxGroup>> GetAllTaxGroupsAsync()
        {
            var list = await _taxGroupRepository.GetAllAsync();
            return list?.OrderByDescending(x => x.TxgId).ToList() ?? new List<TaxGroup>();
        }

        public async Task<IEnumerable<TaxGroup>> GetTaxGroupByIdAsync(int taxGroupId)
        {
            var entity = await _taxGroupRepository.GetByIdAsync(taxGroupId);
            if (entity == null)
            {
                return Enumerable.Empty<TaxGroup>();
            }

            return new List<TaxGroup> { entity };
        }

        public async Task<TaxGroup> UpdateTaxGroupAsync(int taxGroupId, TaxGroup updatedTaxGroup, int userId)
        {
            var existing = await _taxGroupRepository.GetByIdAsync(taxGroupId);
            if (existing == null)
            {
                throw new ArgumentException($"Tax group with id {taxGroupId} not found!");
            }

            if (string.IsNullOrWhiteSpace(updatedTaxGroup.TxgName))
            {
                throw new ArgumentException("Tax group name is required!");
            }

            if (!string.Equals(existing.TxgName, updatedTaxGroup.TxgName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _taxGroupRepository.GetByConditionAsync(x =>
                    x.TxgName == updatedTaxGroup.TxgName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.TxgId != taxGroupId)
                {
                    throw new ArgumentException($"Tax group '{updatedTaxGroup.TxgName}' already exists!");
                }
            }

            existing.TxgName = updatedTaxGroup.TxgName;
            existing.TxgDescription = updatedTaxGroup.TxgDescription;
            existing.TxgIsActive = updatedTaxGroup.TxgIsActive;
            existing.TxgActive = updatedTaxGroup.TxgActive;
            existing.TxgIsEdited = updatedTaxGroup.TxgIsEdited;
            existing.TxgEditedDataReference = updatedTaxGroup.TxgEditedDataReference;
            existing.TxgDataGroupId = updatedTaxGroup.TxgDataGroupId == Guid.Empty ? existing.TxgDataGroupId : updatedTaxGroup.TxgDataGroupId;
            existing.TxgModifiedBy = userId;
            existing.TxgModifiedOn = DateTime.UtcNow;

            await _taxGroupRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
