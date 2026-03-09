using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class MaintenanceTypeService(
    IMaintenanceTypeRepository repository,
    Mapper mapper,
    ILogger<MaintenanceTypeService> logger) : IMaintenanceTypeService
{
    public async Task<MaintenanceTypeServiceDto> AddAsync(AddMaintenanceTypeServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddMaintenanceTypeServiceDto, AddMaintenanceTypeRepositoryDto>(addServiceDto);
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<MaintenanceTypeRepositoryDto, MaintenanceTypeServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<MaintenanceTypeListServiceDto> GetAllAsync(MaintenanceTypeQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<MaintenanceTypeQueryServiceDto, MaintenanceTypeQueryRepositoryDto>(queryDto);
        return mapper.Map<MaintenanceTypeListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<MaintenanceTypeServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<MaintenanceTypeRepositoryDto, MaintenanceTypeServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateMaintenanceTypeServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto =
            mapper.Map<UpdateMaintenanceTypeServiceDto, UpdateMaintenanceTypeRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}