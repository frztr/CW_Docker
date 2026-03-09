using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class MaintenanceHistoryService(
    IMaintenanceHistoryRepository repository,
    IVehicleRepository vehicleRepository,
    IMaintenanceTypeRepository maintenanceTypeRepository,
    IAutomechanicRepository automechanicRepository,
    ILogger<MaintenanceHistoryService> logger,
    Mapper mapper) : IMaintenanceHistoryService
{
    public async Task<MaintenanceHistoryServiceDto> AddAsync(AddMaintenanceHistoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");

        var addRepositoryDto =
            mapper.Map<AddMaintenanceHistoryServiceDto, AddMaintenanceHistoryRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId),
            maintenanceTypeRepository.GetByIdAsync(addRepositoryDto.MaintenanceTypeId),
            automechanicRepository.GetByIdAsync(addRepositoryDto.AutomechanicId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
       return mapper.Map<MaintenanceHistoryRepositoryDto, MaintenanceHistoryServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<MaintenanceHistoryListServiceDto> GetAllAsync(MaintenanceHistoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<MaintenanceHistoryQueryServiceDto, MaintenanceHistoryQueryRepositoryDto>(queryDto);
        return mapper.Map<MaintenanceHistoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<MaintenanceHistoryServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<MaintenanceHistoryRepositoryDto, MaintenanceHistoryServiceDto>(
            await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateMaintenanceHistoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto =
            mapper.Map<UpdateMaintenanceHistoryServiceDto, UpdateMaintenanceHistoryRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.VehicleId.HasValue
                ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value)
                : Task.CompletedTask,
            updateDto.MaintenanceTypeId.HasValue
                ? maintenanceTypeRepository.GetByIdAsync(updateDto.MaintenanceTypeId.Value)
                : Task.CompletedTask,
            updateDto.AutomechanicId.HasValue
                ? automechanicRepository.GetByIdAsync(updateDto.AutomechanicId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}