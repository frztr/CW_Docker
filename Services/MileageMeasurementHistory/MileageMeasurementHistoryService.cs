using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class MileageMeasurementHistoryService(
    IMileageMeasurementHistoryRepository repository,
    IVehicleRepository vehicleRepository,
    ILogger<MileageMeasurementHistoryService> logger,
    Mapper mapper) : IMileageMeasurementHistoryService
{
    public async Task<MileageMeasurementHistoryServiceDto> AddAsync(
        AddMileageMeasurementHistoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto =
            mapper.Map<AddMileageMeasurementHistoryServiceDto, AddMileageMeasurementHistoryRepositoryDto>(
                addServiceDto);
        await Task.WhenAll(
            vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<MileageMeasurementHistoryRepositoryDto, MileageMeasurementHistoryServiceDto>(
            entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<MileageMeasurementHistoryListServiceDto> GetAllAsync(
        MileageMeasurementHistoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto =
            mapper.Map<MileageMeasurementHistoryQueryServiceDto, MileageMeasurementHistoryQueryRepositoryDto>(queryDto);
        return mapper.Map<MileageMeasurementHistoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<MileageMeasurementHistoryServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<MileageMeasurementHistoryRepositoryDto, MileageMeasurementHistoryServiceDto>(
            await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateMileageMeasurementHistoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto =
            mapper.Map<UpdateMileageMeasurementHistoryServiceDto, UpdateMileageMeasurementHistoryRepositoryDto>(
                updateDto);
        await Task.WhenAll(
            updateDto.VehicleId.HasValue
                ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}