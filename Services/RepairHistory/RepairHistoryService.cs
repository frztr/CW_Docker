using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class RepairHistoryService(
    IRepairHistoryRepository repository,
    IVehicleRepository vehicleRepository,
    IAutomechanicRepository automechanicRepository,
    ILogger<RepairHistoryService> logger,
    Mapper mapper) : IRepairHistoryService
{
    public async Task<RepairHistoryServiceDto> AddAsync(AddRepairHistoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddRepairHistoryServiceDto, AddRepairHistoryRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId),
            addRepositoryDto.AutomechanicId.HasValue
                ? automechanicRepository.GetByIdAsync(addRepositoryDto.AutomechanicId.Value)
                : Task.CompletedTask);
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<RepairHistoryRepositoryDto, RepairHistoryServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<RepairHistoryListServiceDto> GetAllAsync(RepairHistoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<RepairHistoryQueryServiceDto, RepairHistoryQueryRepositoryDto>(queryDto);
        return mapper.Map<RepairHistoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<RepairHistoryServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<RepairHistoryRepositoryDto, RepairHistoryServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateRepairHistoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto =
            mapper.Map<UpdateRepairHistoryServiceDto, UpdateRepairHistoryRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.VehicleId.HasValue
                ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value)
                : Task.CompletedTask,
            updateDto.AutomechanicId.HasValue
                ? automechanicRepository.GetByIdAsync(updateDto.AutomechanicId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}