
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class PlannedMaintenanceScheduleService(IPlannedMaintenanceScheduleRepository repository,
IMaintenanceTypeRepository maintenanceTypeRepository,
IVehicleRepository vehicleRepository,
ILogger<PlannedMaintenanceScheduleService> logger,
Mapper mapper) : IPlannedMaintenanceScheduleService
{
    public async Task<PlannedMaintenanceScheduleServiceDto> AddAsync(AddPlannedMaintenanceScheduleServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddPlannedMaintenanceScheduleServiceDto, AddPlannedMaintenanceScheduleRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        maintenanceTypeRepository.GetByIdAsync(addRepositoryDto.MaintenanceTypeId),
		vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<PlannedMaintenanceScheduleRepositoryDto, PlannedMaintenanceScheduleServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<PlannedMaintenanceScheduleListServiceDto> GetAllAsync(PlannedMaintenanceScheduleQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<PlannedMaintenanceScheduleQueryServiceDto,PlannedMaintenanceScheduleQueryRepositoryDto>(queryDto);    
        return mapper.Map<PlannedMaintenanceScheduleListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<PlannedMaintenanceScheduleServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<PlannedMaintenanceScheduleRepositoryDto, PlannedMaintenanceScheduleServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdatePlannedMaintenanceScheduleServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdatePlannedMaintenanceScheduleServiceDto, UpdatePlannedMaintenanceScheduleRepositoryDto>(updateDto);
        await Task.WhenAll(
        updateDto.MaintenanceTypeId.HasValue ? maintenanceTypeRepository.GetByIdAsync(updateDto.MaintenanceTypeId.Value) : Task.CompletedTask,
		updateDto.VehicleId.HasValue ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value) : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}