
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Repositories;
using Assignment1_WebAPI_Part3.Results;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Services
{
    public class PatientService(
        IPatientRepository repository,
        IMapper mapper) : IPatientService
    {
        public async Task<GenericResult<IEnumerable<PatientReadDto>>> GetAllAsync()
        {
            var patients = await repository.GetAllAsync();

            var response = mapper.Map<IEnumerable<PatientReadDto>>(patients);

            return GenericResult<IEnumerable<PatientReadDto>>.Success(response);
        }

        public async Task<GenericResult<PatientReadDto>> GetByIdAsync(int id)
        {
            var patient = await repository.GetByIdAsync(id);

            if (patient is null)
                return GenericResult<PatientReadDto>.Failure(
                    $"Patient with Id = {id} is not found.");

            var response = mapper.Map<PatientReadDto>(patient);

            return GenericResult<PatientReadDto>.Success(response);
        }

        public async Task<GenericResult<PatientReadDto>> CreateAsync(PatientCreateDto dto)
        {
            var patient = mapper.Map<Patient>(dto);

            var model = await repository.CreateAsync(patient);

            if (model is null)
                return GenericResult<PatientReadDto>.Failure("Failed to create patient.");

            var response = mapper.Map<PatientReadDto>(model);

            return GenericResult<PatientReadDto>.Success(response);
        }

        public async Task<GenericResult<bool>> UpdateAsync(int id, PatientUpdateDto dto)
        {
            var patient = await repository.GetByIdAsync(id);

            if (patient is null)
                return GenericResult<bool>.Failure(
                    $"Patient with Id = {id} is not found.");

            mapper.Map(dto, patient);

            var isUpdated = await repository.UpdateAsync(patient);

            return isUpdated
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to update patient.");
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Patient not found.");
        }
    }
}
