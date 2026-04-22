using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface ITaxTemplateService
    {
        Task<TaxTemplate> AddTaxTemplateAsync(TaxTemplate newTaxTemplate, int userId);
        Task<List<TaxTemplate>> GetAllTaxTemplatesAsync();
        Task<IEnumerable<TaxTemplate>> GetTaxTemplateByIdAsync(int taxTemplateId);
        Task<TaxTemplate> UpdateTaxTemplateAsync(int taxTemplateId, TaxTemplate updatedTaxTemplate, int userId);
    }

    public class TaxTemplateService : ITaxTemplateService
    {
        private readonly ITaxTemplateRepository _taxTemplateRepository;

        public TaxTemplateService(ITaxTemplateRepository taxTemplateRepository)
        {
            _taxTemplateRepository = taxTemplateRepository;
        }

        public async Task<TaxTemplate> AddTaxTemplateAsync(TaxTemplate newTaxTemplate, int userId)
        {
            if (newTaxTemplate.TxtId != 0)
            {
                throw new ArgumentException("Tax template already has an ID!");
            }

            if (string.IsNullOrWhiteSpace(newTaxTemplate.TxtName))
            {
                throw new ArgumentException("Tax template name is required!");
            }

            var existingName = (await _taxTemplateRepository.GetByConditionAsync(x =>
                x.TxtName == newTaxTemplate.TxtName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Tax template '{newTaxTemplate.TxtName}' already exists!");
            }

            newTaxTemplate.TxtUniqueIdentifier = newTaxTemplate.TxtUniqueIdentifier == Guid.Empty ? Guid.NewGuid() : newTaxTemplate.TxtUniqueIdentifier;
            newTaxTemplate.TxtDataGroupId = newTaxTemplate.TxtDataGroupId == Guid.Empty ? Guid.NewGuid() : newTaxTemplate.TxtDataGroupId;
            newTaxTemplate.TxtCreatedBy = userId;
            newTaxTemplate.TxtCreatedOn = DateTime.UtcNow;
            newTaxTemplate.TxtModifiedBy = null;
            newTaxTemplate.TxtModifiedOn = null;

            var added = await _taxTemplateRepository.AddAsync(newTaxTemplate);
            if (added == null)
            {
                throw new ArgumentException("Tax template was not added!");
            }

            return added;
        }

        public async Task<List<TaxTemplate>> GetAllTaxTemplatesAsync()
        {
            var list = await _taxTemplateRepository.GetAllAsync();
            return list?.OrderByDescending(x => x.TxtId).ToList() ?? new List<TaxTemplate>();
        }

        public async Task<IEnumerable<TaxTemplate>> GetTaxTemplateByIdAsync(int taxTemplateId)
        {
            var entity = await _taxTemplateRepository.GetByIdAsync(taxTemplateId);
            if (entity == null)
            {
                return Enumerable.Empty<TaxTemplate>();
            }

            return new List<TaxTemplate> { entity };
        }

        public async Task<TaxTemplate> UpdateTaxTemplateAsync(int taxTemplateId, TaxTemplate updatedTaxTemplate, int userId)
        {
            var existing = await _taxTemplateRepository.GetByIdAsync(taxTemplateId);
            if (existing == null)
            {
                throw new ArgumentException($"Tax template with id {taxTemplateId} not found!");
            }

            if (string.IsNullOrWhiteSpace(updatedTaxTemplate.TxtName))
            {
                throw new ArgumentException("Tax template name is required!");
            }

            if (!string.Equals(existing.TxtName, updatedTaxTemplate.TxtName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _taxTemplateRepository.GetByConditionAsync(x =>
                    x.TxtName == updatedTaxTemplate.TxtName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.TxtId != taxTemplateId)
                {
                    throw new ArgumentException($"Tax template '{updatedTaxTemplate.TxtName}' already exists!");
                }
            }

            existing.TxtName = updatedTaxTemplate.TxtName;
            existing.TxtDescription = updatedTaxTemplate.TxtDescription;
            existing.TxtIsActive = updatedTaxTemplate.TxtIsActive;
            existing.TxtActive = updatedTaxTemplate.TxtActive;
            existing.TxtIsEdited = updatedTaxTemplate.TxtIsEdited;
            existing.TxtEditedDataReference = updatedTaxTemplate.TxtEditedDataReference;
            existing.TxtDataGroupId = updatedTaxTemplate.TxtDataGroupId == Guid.Empty ? existing.TxtDataGroupId : updatedTaxTemplate.TxtDataGroupId;
            existing.TxtModifiedBy = userId;
            existing.TxtModifiedOn = DateTime.UtcNow;

            await _taxTemplateRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
