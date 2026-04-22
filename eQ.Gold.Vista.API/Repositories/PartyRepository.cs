using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IPartyRepository : IRepository<Party>
    {
        Task<Party> AddParty(Party party);
        Task<ImageDetail> AddPartyImageDetail(ImageDetail imageDetail);
        Task<Party?> UpdateParty(Party party);
        Task<Party?> GetByPartyId(int id);
        Task<List<Party>> GetAllParties();
    }

    public class PartyRepository : BaseRepository<Party>, IPartyRepository
    {
        public PartyRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Party> AddParty(Party party)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                await _db.Parties.AddAsync(party);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
                return await GetByPartyId(party.PartyId) ?? party;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ImageDetail> AddPartyImageDetail(ImageDetail imageDetail)
        {
            await _db.ImageDetails.AddAsync(imageDetail);
            await _db.SaveChangesAsync();
            return imageDetail;
        }

        public async Task<Party?> UpdateParty(Party party)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var existing = await _db.Parties
                    .Include(p => p.PartyBankDetails)
                    .Include(p => p.PartyContactDetails)
                    .FirstOrDefaultAsync(p => p.PartyId == party.PartyId);

                if (existing == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                _db.Entry(existing).CurrentValues.SetValues(party);
                existing.PartyImageDetails = await _db.ImageDetails
                    .Where(x => x.RefNo == party.PartyId && x.RefType == ImageDetail.PartyReferenceType)
                    .ToListAsync();

                SyncBankDetails(existing, party);
                SyncContactDetails(existing, party);
                SyncImageDetails(existing, party);

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByPartyId(party.PartyId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Party?> GetByPartyId(int id)
        {
            var party = await _db.Parties
                .Include(p => p.PartyBankDetails)
                .Include(p => p.PartyContactDetails)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PartyId == id);

            if (party == null)
            {
                return null;
            }

            party.PartyBankDetails = party.PartyBankDetails
                .OrderBy(d => d.SerialNo).ThenBy(d => d.PartyBankDetailId).ToList();
            party.PartyContactDetails = party.PartyContactDetails
                .OrderBy(d => d.SerialNo).ThenBy(d => d.PartyContactDetailId).ToList();
            party.PartyImageDetails = await _db.ImageDetails
                .AsNoTracking()
                .Where(d => d.RefNo == id && d.RefType == ImageDetail.PartyReferenceType)
                .OrderByDescending(d => d.ImdId).ToListAsync();
            party.PartyTypeName = await _db.PartyTypes
                .AsNoTracking()
                .Where(pt => pt.PttId == party.PartyTypeId)
                .Select(pt => pt.PttName)
                .FirstOrDefaultAsync();
            return party;
        }

        public async Task<List<Party>> GetAllParties()
        {
            var parties = await _db.Parties
                .Include(p => p.PartyBankDetails)
                .Include(p => p.PartyContactDetails)
                .AsNoTracking()
                .OrderByDescending(p => p.PartyId)
                .ToListAsync();

            var partyIds = parties.Select(p => p.PartyId).ToList();
            var images = await _db.ImageDetails
                .AsNoTracking()
                .Where(d => d.RefType == ImageDetail.PartyReferenceType && partyIds.Contains(d.RefNo))
                .OrderByDescending(d => d.ImdId)
                .ToListAsync();

            var partyTypes = await _db.PartyTypes
                .AsNoTracking()
                .ToDictionaryAsync(pt => pt.PttId, pt => pt.PttName);

            foreach (var party in parties)
            {
                party.PartyBankDetails = party.PartyBankDetails
                    .OrderBy(d => d.SerialNo).ThenBy(d => d.PartyBankDetailId).ToList();
                party.PartyContactDetails = party.PartyContactDetails
                    .OrderBy(d => d.SerialNo).ThenBy(d => d.PartyContactDetailId).ToList();
                party.PartyImageDetails = images
                    .Where(d => d.RefNo == party.PartyId)
                    .ToList();
                party.PartyTypeName = party.PartyTypeId.HasValue &&
                    partyTypes.TryGetValue(party.PartyTypeId.Value, out var typeName)
                    ? typeName
                    : null;
            }

            return parties;
        }

        public override async Task<Party?> GetByIdAsync(int id)
        {
            return await GetByPartyId(id);
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Parties.Select(p => p.PartyId).DefaultIfEmpty().Max();
        }

        private void SyncBankDetails(Party existing, Party incoming)
        {
            var incomingList = incoming.PartyBankDetails?.ToList() ?? new List<PartyBankDetail>();
            var incomingIds = incomingList
                .Where(x => x.PartyBankDetailId > 0)
                .Select(x => x.PartyBankDetailId)
                .ToHashSet();

            foreach (var dbItem in existing.PartyBankDetails.ToList())
            {
                if (!incomingIds.Contains(dbItem.PartyBankDetailId))
                {
                    _db.PartyBankDetails.Remove(dbItem);
                }
            }

            foreach (var item in incomingList)
            {
                item.PartyId = existing.PartyId;
                item.RefType = PartyBankDetail.PartyReferenceType;

                if (item.PartyBankDetailId == 0)
                {
                    existing.PartyBankDetails.Add(item);
                    continue;
                }

                var dbItem = existing.PartyBankDetails.FirstOrDefault(x => x.PartyBankDetailId == item.PartyBankDetailId);
                if (dbItem != null)
                {
                    _db.Entry(dbItem).CurrentValues.SetValues(item);
                }
            }
        }

        private void SyncContactDetails(Party existing, Party incoming)
        {
            var incomingList = incoming.PartyContactDetails?.ToList() ?? new List<PartyContactDetail>();
            var incomingIds = incomingList
                .Where(x => x.PartyContactDetailId > 0)
                .Select(x => x.PartyContactDetailId)
                .ToHashSet();

            foreach (var dbItem in existing.PartyContactDetails.ToList())
            {
                if (!incomingIds.Contains(dbItem.PartyContactDetailId))
                {
                    _db.PartyContactDetails.Remove(dbItem);
                }
            }

            foreach (var item in incomingList)
            {
                item.PartyId = existing.PartyId;
                item.RefType = PartyContactDetail.PartyReferenceType;

                if (item.PartyContactDetailId == 0)
                {
                    existing.PartyContactDetails.Add(item);
                    continue;
                }

                var dbItem = existing.PartyContactDetails.FirstOrDefault(x => x.PartyContactDetailId == item.PartyContactDetailId);
                if (dbItem != null)
                {
                    _db.Entry(dbItem).CurrentValues.SetValues(item);
                }
            }
        }

        private void SyncImageDetails(Party existing, Party incoming)
        {
            var incomingList = incoming.PartyImageDetails?.ToList() ?? new List<ImageDetail>();
            var incomingIds = incomingList
                .Where(x => x.ImdId > 0)
                .Select(x => x.ImdId)
                .ToHashSet();

            foreach (var dbItem in existing.PartyImageDetails.ToList())
            {
                if (!incomingIds.Contains(dbItem.ImdId))
                {
                    _db.ImageDetails.Remove(dbItem);
                }
            }

            foreach (var item in incomingList)
            {
                item.RefNo = existing.PartyId;
                item.RefType = ImageDetail.PartyReferenceType;

                if (item.ImdId == 0)
                {
                    existing.PartyImageDetails.Add(item);
                    continue;
                }

                var dbItem = existing.PartyImageDetails.FirstOrDefault(x => x.ImdId == item.ImdId);
                if (dbItem != null)
                {
                    _db.Entry(dbItem).CurrentValues.SetValues(item);
                }
            }
        }
    }
}
