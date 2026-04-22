using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;
using Microsoft.AspNetCore.Http;

namespace eQ.Gold.Vista.API.Services
{
    public interface IPartyService
    {
        Task<Party> AddParty(Party party, IFormFile? imageFile = null);
        Task<Party> UpdateParty(int id, Party party);
        Task<Party?> GetByPartyId(int id);
        Task<List<Party>> GetAllParties();
    }

    public class PartyService : IPartyService
    {
        private const string StorageRootPath = @"D:\Eqgoldvista";
        private readonly IPartyRepository _partyRepository;

        public PartyService(IPartyRepository partyRepository)
        {
            _partyRepository = partyRepository;
        }

        public async Task<Party> AddParty(Party party, IFormFile? imageFile = null)
        {
            party.PartyBankDetails ??= new List<PartyBankDetail>();
            party.PartyContactDetails ??= new List<PartyContactDetail>();
            party.PartyImageDetails ??= new List<ImageDetail>();

            if (party.PartyId != 0)
            {
                throw new ArgumentException("Party already has an ID.");
            }

            if (string.IsNullOrWhiteSpace(party.PartyCode))
            {
                throw new ArgumentException("Party code is required.");
            }

            if (string.IsNullOrWhiteSpace(party.PartyName))
            {
                throw new ArgumentException("Party name is required.");
            }

            var duplicateCode = (await _partyRepository
                .GetByConditionAsync(p => p.PartyCode == party.PartyCode))
                .FirstOrDefault();

            if (duplicateCode != null)
            {
                throw new ArgumentException($"Party code '{party.PartyCode}' already exists.");
            }

            var now = DateTime.UtcNow;
            party.PartyUniqueIdentifier = party.PartyUniqueIdentifier == Guid.Empty ? Guid.NewGuid() : party.PartyUniqueIdentifier;
            party.PartyCreatedOn = party.PartyCreatedOn == default ? now : party.PartyCreatedOn;
            InitializeNewChildren(party, now);

            var addedParty = await _partyRepository.AddParty(party);

            if (imageFile != null && imageFile.Length > 0)
            {
                var imageDetail = await SavePartyImageAsync(addedParty.PartyId, addedParty.PartyCreatedBy, imageFile, now);
                await _partyRepository.AddPartyImageDetail(imageDetail);
            }

            return await _partyRepository.GetByPartyId(addedParty.PartyId) ?? addedParty;
        }

        public async Task<Party> UpdateParty(int id, Party party)
        {
            party.PartyBankDetails ??= new List<PartyBankDetail>();
            party.PartyContactDetails ??= new List<PartyContactDetail>();
            party.PartyImageDetails ??= new List<ImageDetail>();

            var existing = await _partyRepository.GetByPartyId(id);
            if (existing == null)
            {
                throw new ArgumentException($"Party with id {id} not found.");
            }

            if (string.IsNullOrWhiteSpace(party.PartyCode))
            {
                throw new ArgumentException("Party code is required.");
            }

            if (string.IsNullOrWhiteSpace(party.PartyName))
            {
                throw new ArgumentException("Party name is required.");
            }

            var duplicateCode = (await _partyRepository
                .GetByConditionAsync(p => p.PartyCode == party.PartyCode && p.PartyId != id))
                .FirstOrDefault();

            if (duplicateCode != null)
            {
                throw new ArgumentException($"Party code '{party.PartyCode}' already exists.");
            }

            party.PartyId = id;
            party.PartyCreatedBy = existing.PartyCreatedBy;
            party.PartyCreatedOn = existing.PartyCreatedOn;
            party.PartyUniqueIdentifier = existing.PartyUniqueIdentifier;
            party.PartyModifiedOn = DateTime.UtcNow;
            InitializeUpdateChildren(party, existing, DateTime.UtcNow);

            var updated = await _partyRepository.UpdateParty(party);
            if (updated == null)
            {
                throw new ArgumentException($"Party with id {id} not found.");
            }

            return updated;
        }

        public async Task<Party?> GetByPartyId(int id)
        {
            return await _partyRepository.GetByPartyId(id);
        }

        public async Task<List<Party>> GetAllParties()
        {
            return await _partyRepository.GetAllParties();
        }

        private static void InitializeNewChildren(Party party, DateTime now)
        {
            foreach (var bank in party.PartyBankDetails)
            {
                bank.RefType = PartyBankDetail.PartyReferenceType;
                bank.UniqueIdentifier = bank.UniqueIdentifier == Guid.Empty ? Guid.NewGuid() : bank.UniqueIdentifier;
                bank.CreatedOn = bank.CreatedOn == default ? now : bank.CreatedOn;
                bank.IsActive = true;
                bank.Active = true;
            }

            foreach (var contact in party.PartyContactDetails)
            {
                contact.RefType = PartyContactDetail.PartyReferenceType;
                contact.UniqueIdentifier = contact.UniqueIdentifier == Guid.Empty ? Guid.NewGuid() : contact.UniqueIdentifier;
                contact.CreatedOn = contact.CreatedOn == default ? now : contact.CreatedOn;
                contact.IsActive = true;
                contact.Active = true;
            }

            foreach (var image in party.PartyImageDetails)
            {
                image.RefType = ImageDetail.PartyReferenceType;
                image.CreatedOn = image.CreatedOn == default ? now : image.CreatedOn;
            }
        }

        private static void InitializeUpdateChildren(Party incoming, Party existing, DateTime now)
        {
            foreach (var bank in incoming.PartyBankDetails)
            {
                var dbItem = existing.PartyBankDetails.FirstOrDefault(x => x.PartyBankDetailId == bank.PartyBankDetailId);
                bank.PartyId = incoming.PartyId;
                bank.RefType = PartyBankDetail.PartyReferenceType;
                bank.UniqueIdentifier = dbItem?.UniqueIdentifier ?? (bank.UniqueIdentifier == Guid.Empty ? Guid.NewGuid() : bank.UniqueIdentifier);
                bank.CreatedOn = dbItem?.CreatedOn ?? (bank.CreatedOn == default ? now : bank.CreatedOn);
                bank.CreatedBy = dbItem?.CreatedBy ?? bank.CreatedBy;
                bank.ModifiedOn = now;
                bank.ModifiedBy = incoming.PartyModifiedBy;
                bank.IsActive = true;
                bank.Active = true;
            }

            foreach (var contact in incoming.PartyContactDetails)
            {
                var dbItem = existing.PartyContactDetails.FirstOrDefault(x => x.PartyContactDetailId == contact.PartyContactDetailId);
                contact.PartyId = incoming.PartyId;
                contact.RefType = PartyContactDetail.PartyReferenceType;
                contact.UniqueIdentifier = dbItem?.UniqueIdentifier ?? (contact.UniqueIdentifier == Guid.Empty ? Guid.NewGuid() : contact.UniqueIdentifier);
                contact.CreatedOn = dbItem?.CreatedOn ?? (contact.CreatedOn == default ? now : contact.CreatedOn);
                contact.CreatedBy = dbItem?.CreatedBy ?? contact.CreatedBy;
                contact.ModifiedOn = now;
                contact.ModifiedBy = incoming.PartyModifiedBy;
                contact.IsActive = true;
                contact.Active = true;
            }

            foreach (var image in incoming.PartyImageDetails)
            {
                var dbItem = existing.PartyImageDetails.FirstOrDefault(x => x.ImdId == image.ImdId);
                image.RefNo = incoming.PartyId;
                image.RefType = ImageDetail.PartyReferenceType;
                image.CreatedOn = dbItem?.CreatedOn ?? (image.CreatedOn == default ? now : image.CreatedOn);
                image.CreatedBy = dbItem?.CreatedBy ?? image.CreatedBy;
            }
        }

        private async Task<ImageDetail> SavePartyImageAsync(int partyId, int createdBy, IFormFile imageFile, DateTime now)
        {
            var folderName = "Party";
            var relativeFolder = Path.Combine("uploads", folderName, partyId.ToString());
            var folderRoot = Path.Combine(StorageRootPath, relativeFolder);
            Directory.CreateDirectory(folderRoot);

            var extension = Path.GetExtension(imageFile.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folderRoot, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            var relativePath = Path.Combine(relativeFolder, fileName).Replace("\\", "/");

            return new ImageDetail
            {
                RefNo = partyId,
                RefType = ImageDetail.PartyReferenceType,
                ImagePath = relativePath,
                Format = extension,
                CreatedBy = createdBy,
                CreatedOn = now
            };
        }
    }
}
