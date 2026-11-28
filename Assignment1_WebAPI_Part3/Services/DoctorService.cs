
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Repositories;
using Assignment1_WebAPI_Part3.Results;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Services
{
    public class DoctorService(
        IDoctorRepository repository,
        IMapper mapper) : IDoctorService
    {
        public async Task<GenericResult<IEnumerable<DoctorReadDto>>> GetAllAsync()
        {
            var doctors = await repository.GetAllAsync();

            var response = mapper.Map<IEnumerable<DoctorReadDto>>(doctors);

            return GenericResult<IEnumerable<DoctorReadDto>>.Success(response);
        }

        public async Task<GenericResult<DoctorReadDto>> GetByIdAsync(int id)
        {
            var doctor = await repository.GetByIdAsync(id);

            if (doctor is null)
                return GenericResult<DoctorReadDto>.Failure(
                    $"Doctor with Id = {id} is not found.");

            var response = mapper.Map<DoctorReadDto>(doctor);

            return GenericResult<DoctorReadDto>.Success(response);
        }

        public async Task<GenericResult<DoctorReadDto>> CreateAsync(DoctorCreateDto dto)
        {
            var doctor = mapper.Map<Doctor>(dto);

            var model = await repository.CreateAsync(doctor);

            if (model is null)
                return GenericResult<DoctorReadDto>.Failure("Failed to create doctor.");

            var response = mapper.Map<DoctorReadDto>(model);

            return GenericResult<DoctorReadDto>.Success(response);
        }

        public async Task<GenericResult<bool>> UpdateAsync(int id, DoctorUpdateDto dto)
        {
            var doctor = await repository.GetByIdAsync(id);

            if (doctor is null)
                return GenericResult<bool>.Failure(
                    $"Doctor with Id = {id} is not found.");

            mapper.Map(dto, doctor);

            var isUpdated = await repository.UpdateAsync(doctor);

            return isUpdated
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to update doctor.");
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Doctor not found.");
        }
    }
}
