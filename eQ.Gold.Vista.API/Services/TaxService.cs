using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface ITaxService
    {
        Task<Tax> AddTaxAsync(Tax newTax, int userId);
        Task<List<Tax>> GetAllTaxesAsync();
        Task<IEnumerable<Tax>> GetTaxByIdAsync(int taxId);
        Task<Tax> UpdateTaxAsync(int taxId, Tax updatedTax, int userId);
    }

    public class TaxService : ITaxService
    {
        private readonly ITaxRepository _taxRepository;
        private readonly ITaxGroupRepository _taxGroupRepository;

        public TaxService(ITaxRepository taxRepository, ITaxGroupRepository taxGroupRepository)
        {
            _taxRepository = taxRepository;
            _taxGroupRepository = taxGroupRepository;
        }

        public async Task<Tax> AddTaxAsync(Tax newTax, int userId)
        {
            if (newTax.TaxId != 0)
            {
                throw new ArgumentException("Tax already has an ID!");
            }

            if (newTax.TaxGroupId <= 0)
            {
                throw new ArgumentException("Tax group id is required!");
            }

            if (string.IsNullOrWhiteSpace(newTax.TaxName))
            {
                throw new ArgumentException("Tax name is required!");
            }

            var taxGroup = await _taxGroupRepository.GetByIdAsync(newTax.TaxGroupId);
            if (taxGroup == null)
            {
                throw new ArgumentException($"Tax group with id {newTax.TaxGroupId} not found!");
            }

            var existingName = (await _taxRepository.GetByConditionAsync(x =>
                x.TaxName == newTax.TaxName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Tax '{newTax.TaxName}' already exists!");
            }

            newTax.TaxUniqueIdentifier = newTax.TaxUniqueIdentifier == Guid.Empty ? Guid.NewGuid() : newTax.TaxUniqueIdentifier;
            newTax.TaxDataGroupId = newTax.TaxDataGroupId == Guid.Empty ? Guid.NewGuid() : newTax.TaxDataGroupId;
            newTax.TaxCreatedBy = userId;
            newTax.TaxCreatedOn = DateTime.UtcNow;
            newTax.TaxModifiedBy = null;
            newTax.TaxModifiedOn = null;

            var added = await _taxRepository.AddAsync(newTax);
            if (added == null)
            {
                throw new ArgumentException("Tax was not added!");
            }

            return added;
        }

        public async Task<List<Tax>> GetAllTaxesAsync()
        {
            var list = await _taxRepository.GetAllAsync();
            return list?.OrderByDescending(x => x.TaxId).ToList() ?? new List<Tax>();
        }

        public async Task<IEnumerable<Tax>> GetTaxByIdAsync(int taxId)
        {
            var entity = await _taxRepository.GetByIdAsync(taxId);
            if (entity == null)
            {
                return Enumerable.Empty<Tax>();
            }

            return new List<Tax> { entity };
        }

        public async Task<Tax> UpdateTaxAsync(int taxId, Tax updatedTax, int userId)
        {
            var existing = await _taxRepository.GetByIdAsync(taxId);
            if (existing == null)
            {
                throw new ArgumentException($"Tax with id {taxId} not found!");
            }

            if (updatedTax.TaxGroupId <= 0)
            {
                throw new ArgumentException("Tax group id is required!");
            }

            if (string.IsNullOrWhiteSpace(updatedTax.TaxName))
            {
                throw new ArgumentException("Tax name is required!");
            }

            var taxGroup = await _taxGroupRepository.GetByIdAsync(updatedTax.TaxGroupId);
            if (taxGroup == null)
            {
                throw new ArgumentException($"Tax group with id {updatedTax.TaxGroupId} not found!");
            }

            if (!string.Equals(existing.TaxName, updatedTax.TaxName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _taxRepository.GetByConditionAsync(x =>
                    x.TaxName == updatedTax.TaxName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.TaxId != taxId)
                {
                    throw new ArgumentException($"Tax '{updatedTax.TaxName}' already exists!");
                }
            }

            existing.TaxGroupId = updatedTax.TaxGroupId;
            existing.TaxName = updatedTax.TaxName;
            existing.TaxDescription = updatedTax.TaxDescription;
            existing.TaxPercentage = updatedTax.TaxPercentage;
            existing.TaxIsActive = updatedTax.TaxIsActive;
            existing.TaxActive = updatedTax.TaxActive;
            existing.TaxIsEdited = updatedTax.TaxIsEdited;
            existing.TaxEditedDataReference = updatedTax.TaxEditedDataReference;
            existing.TaxDataGroupId = updatedTax.TaxDataGroupId == Guid.Empty ? existing.TaxDataGroupId : updatedTax.TaxDataGroupId;
            existing.TaxModifiedBy = userId;
            existing.TaxModifiedOn = DateTime.UtcNow;

            await _taxRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
