
using Assignment1_WebAPI_Part3.DTOs;
using Assignment1_WebAPI_Part3.Entities;
using Assignment1_WebAPI_Part3.Repositories;
using Assignment1_WebAPI_Part3.Results;
using AutoMapper;

namespace Assignment1_WebAPI_Part3.Services
{
    public class AppointmentService(
        IAppointmentRepository repository,
        IMapper mapper) : IAppointmentService
    {
        public async Task<GenericResult<IEnumerable<AppointmentReadDto>>> GetAllAsync()
        {
            var appointments = await repository.GetAllAsync();

            var response = mapper.Map<IEnumerable<AppointmentReadDto>>(appointments);

            return GenericResult<IEnumerable<AppointmentReadDto>>.Success(response);
        }

        public async Task<GenericResult<AppointmentReadDto>> GetByIdAsync(
            int patientId, int doctorId)
        {
            var appointment = await repository.GetByIdAsync(patientId, doctorId);

            if (appointment is null)
                return GenericResult<AppointmentReadDto>.Failure(
                    "Appointment not found.");

            var response = mapper.Map<AppointmentReadDto>(appointment);

            return GenericResult<AppointmentReadDto>.Success(response);
        }

        public async Task<GenericResult<AppointmentReadDto>> CreateAsync(
            AppointmentCreateDto dto)
        {
            var appointment = mapper.Map<Appointment>(dto);

            var model = await repository.CreateAsync(appointment);

            if (model is null)
                return GenericResult<AppointmentReadDto>.Failure(
                    "Failed to create appointment.");

            var response = mapper.Map<AppointmentReadDto>(model);

            return GenericResult<AppointmentReadDto>.Success(response);
        }

        public async Task<GenericResult<bool>> UpdateAsync(
            int patientId, int doctorId, AppointmentUpdateDto dto)
        {
            var appointment = await repository.GetByIdAsync(patientId, doctorId);

            if (appointment is null)
                return GenericResult<bool>.Failure(
                    "Appointment not found.");

            mapper.Map(dto, appointment);

            var isUpdated = await repository.UpdateAsync(appointment);

            return isUpdated
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to update appointment.");
        }

        public async Task<GenericResult<bool>> DeleteAsync(
            int patientId, int doctorId)
        {
            var isDeleted = await repository.DeleteAsync(patientId, doctorId);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Appointment not found.");
        }
    }
}
