using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface IMeasurementService
    {
        Task<Measurement> AddMeasurementAsync(Measurement newMeasurement, int userId);
        Task<List<Measurement>> GetAllMeasurementsAsync();
        Task<IEnumerable<Measurement>> GetMeasurementByIdAsync(int measurementId);
        Task<Measurement> UpdateMeasurementAsync(int measurementId, Measurement updatedMeasurement, int userId);
    }

    public class MeasurementService : IMeasurementService
    {
        private readonly IMeasurementRepository _measurementRepository;

        public MeasurementService(IMeasurementRepository measurementRepository)
        {
            _measurementRepository = measurementRepository;
        }

        public async Task<Measurement> AddMeasurementAsync(Measurement newMeasurement, int userId)
        {
            if (newMeasurement.MsrId != 0)
            {
                throw new ArgumentException("Measurement already has an ID!");
            }

            if (string.IsNullOrWhiteSpace(newMeasurement.MsrName))
            {
                throw new ArgumentException("Measurement name is required!");
            }

            if (string.IsNullOrWhiteSpace(newMeasurement.MsrShortName))
            {
                throw new ArgumentException("Measurement short name is required!");
            }

            if (string.IsNullOrWhiteSpace(newMeasurement.MsrDescription))
            {
                throw new ArgumentException("Measurement description is required!");
            }

            var existingName = (await _measurementRepository.GetByConditionAsync(m =>
                m.MsrName == newMeasurement.MsrName)).FirstOrDefault();
            if (existingName != null)
            {
                throw new ArgumentException($"Measurement '{newMeasurement.MsrName}' already exists!");
            }

            var existingShortName = (await _measurementRepository.GetByConditionAsync(m =>
                m.MsrShortName == newMeasurement.MsrShortName)).FirstOrDefault();
            if (existingShortName != null)
            {
                throw new ArgumentException($"Measurement short name '{newMeasurement.MsrShortName}' already exists!");
            }

            newMeasurement.MsrCreatedBy = userId;
            newMeasurement.MsrCreatedOn = DateTime.UtcNow;
            newMeasurement.MsrModifiedBy = null;
            newMeasurement.MsrModifiedOn = null;

            var added = await _measurementRepository.AddAsync(newMeasurement);
            if (added == null)
            {
                throw new ArgumentException("Measurement was not added!");
            }

            return added;
        }

        public async Task<List<Measurement>> GetAllMeasurementsAsync()
        {
            var list = await _measurementRepository.GetAllAsync();
            return list?
                .OrderByDescending(x => x.MsrId)
                .ToList() ?? new List<Measurement>();
        }

        public async Task<IEnumerable<Measurement>> GetMeasurementByIdAsync(int measurementId)
        {
            var entity = await _measurementRepository.GetByIdAsync(measurementId);
            if (entity == null)
            {
                return Enumerable.Empty<Measurement>();
            }

            return new List<Measurement> { entity };
        }

        public async Task<Measurement> UpdateMeasurementAsync(int measurementId, Measurement updatedMeasurement, int userId)
        {
            var existing = await _measurementRepository.GetByIdAsync(measurementId);
            if (existing == null)
            {
                throw new ArgumentException($"Measurement with id {measurementId} not found!");
            }

            if (string.IsNullOrWhiteSpace(updatedMeasurement.MsrName))
            {
                throw new ArgumentException("Measurement name is required!");
            }

            if (string.IsNullOrWhiteSpace(updatedMeasurement.MsrShortName))
            {
                throw new ArgumentException("Measurement short name is required!");
            }

            if (string.IsNullOrWhiteSpace(updatedMeasurement.MsrDescription))
            {
                throw new ArgumentException("Measurement description is required!");
            }

            if (!string.Equals(existing.MsrName, updatedMeasurement.MsrName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateName = (await _measurementRepository.GetByConditionAsync(m =>
                    m.MsrName == updatedMeasurement.MsrName)).FirstOrDefault();
                if (duplicateName != null && duplicateName.MsrId != measurementId)
                {
                    throw new ArgumentException($"Measurement '{updatedMeasurement.MsrName}' already exists!");
                }
            }

            if (!string.Equals(existing.MsrShortName, updatedMeasurement.MsrShortName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicateShortName = (await _measurementRepository.GetByConditionAsync(m =>
                    m.MsrShortName == updatedMeasurement.MsrShortName)).FirstOrDefault();
                if (duplicateShortName != null && duplicateShortName.MsrId != measurementId)
                {
                    throw new ArgumentException($"Measurement short name '{updatedMeasurement.MsrShortName}' already exists!");
                }
            }

            existing.MsrName = updatedMeasurement.MsrName;
            existing.MsrShortName = updatedMeasurement.MsrShortName;
            existing.MsrIsBase = updatedMeasurement.MsrIsBase;
            existing.MsrEquivalentValueWithBase = updatedMeasurement.MsrEquivalentValueWithBase;
            existing.MsrIsVaried = updatedMeasurement.MsrIsVaried;
            existing.MsrDescription = updatedMeasurement.MsrDescription;
            existing.MsrIsActive = updatedMeasurement.MsrIsActive;
            existing.MsrModifiedBy = userId;
            existing.MsrModifiedOn = DateTime.UtcNow;

            await _measurementRepository.UpdateAsync(existing);
            return existing;
        }
    }
}
