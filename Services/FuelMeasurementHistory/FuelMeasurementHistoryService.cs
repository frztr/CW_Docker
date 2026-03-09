
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class FuelMeasurementHistoryService(IFuelMeasurementHistoryRepository repository,
IVehicleRepository vehicleRepository,
ILogger<FuelMeasurementHistoryService> logger,
Mapper mapper) : IFuelMeasurementHistoryService
{
    public async Task<FuelMeasurementHistoryServiceDto> AddAsync(AddFuelMeasurementHistoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddFuelMeasurementHistoryServiceDto, AddFuelMeasurementHistoryRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<FuelMeasurementHistoryRepositoryDto, FuelMeasurementHistoryServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<FuelMeasurementHistoryListServiceDto> GetAllAsync(FuelMeasurementHistoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<FuelMeasurementHistoryQueryServiceDto,FuelMeasurementHistoryQueryRepositoryDto>(queryDto);    
        return mapper.Map<FuelMeasurementHistoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<FuelMeasurementHistoryServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<FuelMeasurementHistoryRepositoryDto, FuelMeasurementHistoryServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateFuelMeasurementHistoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateFuelMeasurementHistoryServiceDto, UpdateFuelMeasurementHistoryRepositoryDto>(updateDto);
        await Task.WhenAll(
        updateDto.VehicleId.HasValue ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value) : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}