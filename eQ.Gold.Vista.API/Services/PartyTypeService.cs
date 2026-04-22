using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface IPartyTypeService
    {
        Task<PartyType> AddPartyTypeAsync(PartyType newPartyType);
        Task<List<PartyType>> GetAllPartyTypeAsync();
        Task<IEnumerable<PartyType>> GetPartyTypeByIdAsync(int partyTypeId);
        Task<PartyType> UpdatePartyTypeAsync(int partyTypeId, PartyType updatedPartyType);
    }

    public class PartyTypeService : IPartyTypeService
    {
        private readonly IPartyTypeRepository _partyTypeRepository;

        public PartyTypeService(IPartyTypeRepository partyTypeRepository)
        {
            _partyTypeRepository = partyTypeRepository;
        }

        public async Task<PartyType> AddPartyTypeAsync(PartyType newPartyType)
        {
            if (newPartyType.PttId != 0)
            {
                throw new ArgumentException("Party type already has an ID.");
            }

            if (string.IsNullOrWhiteSpace(newPartyType.PttName))
            {
                throw new ArgumentException("Party type name is required.");
            }

            var existingName = (await _partyTypeRepository.GetByConditionAsync(x =>
                x.PttName == newPartyType.PttName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Party type '{newPartyType.PttName}' already exists.");
            }

            if (!string.IsNullOrWhiteSpace(newPartyType.PttCode))
            {
                var existingCode = (await _partyTypeRepository.GetByConditionAsync(x =>
                    x.PttCode == newPartyType.PttCode)).FirstOrDefault();
                if (existingCode != null)
                {
                    throw new ArgumentException($"Party type code '{newPartyType.PttCode}' already exists.");
                }
            }

            newPartyType.PttUniqueIdentifier = newPartyType.PttUniqueIdentifier == Guid.Empty ? Guid.NewGuid() : newPartyType.PttUniqueIdentifier;
            newPartyType.PttCreatedOn = newPartyType.PttCreatedOn == default ? DateTime.UtcNow : newPartyType.PttCreatedOn;
            newPartyType.PttActive = true;
            newPartyType.PttIsActive ??= true;
            newPartyType.PttModifiedBy = null;
            newPartyType.PttModifiedOn = null;

            var added = await _partyTypeRepository.AddAsync(newPartyType);
            if (added == null)
            {
                throw new ArgumentException("Party type was not added.");
            }

            return added;
        }

        public async Task<List<PartyType>> GetAllPartyTypeAsync()
        {
            var list = await _partyTypeRepository.GetAllAsync();
            return list?.OrderByDescending(x => x.PttId).ToList() ?? new List<PartyType>();
        }

        public async Task<IEnumerable<PartyType>> GetPartyTypeByIdAsync(int partyTypeId)
        {
            var entity = await _partyTypeRepository.GetByIdAsync(partyTypeId);
            if (entity == null)
            {
                return Enumerable.Empty<PartyType>();
            }

            return new List<PartyType> { entity };
        }

        public async Task<PartyType> UpdatePartyTypeAsync(int partyTypeId, PartyType updatedPartyType)
        {
            var existing = await _partyTypeRepository.GetByIdAsync(partyTypeId);
            if (existing == null)
            {
                throw new ArgumentException($"Party type with id {partyTypeId} not found.");
            }

            if (string.IsNullOrWhiteSpace(updatedPartyType.PttName))
            {
                throw new ArgumentException("Party type name is required.");
            }

            if (!string.Equals(existing.PttName, updatedPartyType.PttName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _partyTypeRepository.GetByConditionAsync(x =>
                    x.PttName == updatedPartyType.PttName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.PttId != partyTypeId)
                {
                    throw new ArgumentException($"Party type '{updatedPartyType.PttName}' already exists.");
                }
            }

            if (!string.IsNullOrWhiteSpace(updatedPartyType.PttCode) &&
                !string.Equals(existing.PttCode, updatedPartyType.PttCode, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateCode = (await _partyTypeRepository.GetByConditionAsync(x =>
                    x.PttCode == updatedPartyType.PttCode)).FirstOrDefault();
                if (duplicateCode != null && duplicateCode.PttId != partyTypeId)
                {
                    throw new ArgumentException($"Party type code '{updatedPartyType.PttCode}' already exists.");
                }
            }

            existing.PttName = updatedPartyType.PttName;
            existing.PttCode = updatedPartyType.PttCode;
            existing.PttShortName = updatedPartyType.PttShortName;
            existing.PttDescription = updatedPartyType.PttDescription;
            existing.PttIsActive = updatedPartyType.PttIsActive;
            existing.PttActive = updatedPartyType.PttActive;
            existing.PttIsEdited = updatedPartyType.PttIsEdited;
            existing.PttEditedDataReference = updatedPartyType.PttEditedDataReference;
            existing.PttDataGroupId = updatedPartyType.PttDataGroupId == Guid.Empty ? existing.PttDataGroupId : updatedPartyType.PttDataGroupId;
            existing.PttModifiedBy = updatedPartyType.PttModifiedBy;
            existing.PttModifiedOn = DateTime.UtcNow;

            await _partyTypeRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
