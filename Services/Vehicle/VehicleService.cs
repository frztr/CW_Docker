using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class VehicleService(
    IVehicleRepository repository,
    IVehicleModelRepository vehicleModelRepository,
    IVehicleStatusRepository vehicleStatusRepository,
    ILogger<VehicleService> logger,
    Mapper mapper) : IVehicleService
{
    public async Task<VehicleServiceDto> AddAsync(AddVehicleServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddVehicleServiceDto, AddVehicleRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            vehicleModelRepository.GetByIdAsync(addRepositoryDto.VehiclemodelId),
            vehicleStatusRepository.GetByIdAsync(addRepositoryDto.StatusId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehicleRepositoryDto, VehicleServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehicleListServiceDto> GetAllAsync(VehicleQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<VehicleQueryServiceDto, VehicleQueryRepositoryDto>(queryDto);
        return mapper.Map<VehicleListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehicleServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<VehicleRepositoryDto, VehicleServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehicleServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateVehicleServiceDto, UpdateVehicleRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.VehiclemodelId.HasValue
                ? vehicleModelRepository.GetByIdAsync(updateDto.VehiclemodelId.Value)
                : Task.CompletedTask,
            updateDto.StatusId.HasValue
                ? vehicleStatusRepository.GetByIdAsync(updateDto.StatusId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}