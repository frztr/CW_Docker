
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class RefuelingHistoryService(IRefuelingHistoryRepository repository,
IOilTypeRepository oilTypeRepository,
IVehicleRepository vehicleRepository,
IDriverRepository driverRepository,
ILogger<RefuelingHistoryService> logger,
Mapper mapper) : IRefuelingHistoryService
{
    public async Task<RefuelingHistoryServiceDto> AddAsync(AddRefuelingHistoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddRefuelingHistoryServiceDto, AddRefuelingHistoryRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        oilTypeRepository.GetByIdAsync(addRepositoryDto.OilTypeId),
		vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId),
		driverRepository.GetByIdAsync(addRepositoryDto.DriverId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<RefuelingHistoryRepositoryDto, RefuelingHistoryServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<RefuelingHistoryListServiceDto> GetAllAsync(RefuelingHistoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<RefuelingHistoryQueryServiceDto,RefuelingHistoryQueryRepositoryDto>(queryDto);    
        return mapper.Map<RefuelingHistoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<RefuelingHistoryServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<RefuelingHistoryRepositoryDto, RefuelingHistoryServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateRefuelingHistoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateRefuelingHistoryServiceDto, UpdateRefuelingHistoryRepositoryDto>(updateDto);
        await Task.WhenAll(
        updateDto.OilTypeId.HasValue ? oilTypeRepository.GetByIdAsync(updateDto.OilTypeId.Value) : Task.CompletedTask,
		updateDto.VehicleId.HasValue ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value) : Task.CompletedTask,
		updateDto.DriverId.HasValue ? driverRepository.GetByIdAsync(updateDto.DriverId.Value) : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}