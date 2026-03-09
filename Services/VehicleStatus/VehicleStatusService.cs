
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class VehicleStatusService(IVehicleStatusRepository repository,
Mapper mapper,
ILogger<VehicleStatusService> logger) : IVehicleStatusService
{
    public async Task<VehicleStatusServiceDto> AddAsync(AddVehicleStatusServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddVehicleStatusServiceDto, AddVehicleStatusRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehicleStatusRepositoryDto, VehicleStatusServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehicleStatusListServiceDto> GetAllAsync(VehicleStatusQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<VehicleStatusQueryServiceDto,VehicleStatusQueryRepositoryDto>(queryDto);    
        return mapper.Map<VehicleStatusListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehicleStatusServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<VehicleStatusRepositoryDto, VehicleStatusServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehicleStatusServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateVehicleStatusServiceDto, UpdateVehicleStatusRepositoryDto>(updateDto);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}