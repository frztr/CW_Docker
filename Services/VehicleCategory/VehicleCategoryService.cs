
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class VehicleCategoryService(IVehicleCategoryRepository repository,
Mapper mapper,
ILogger<VehicleCategoryService> logger) : IVehicleCategoryService
{
    public async Task<VehicleCategoryServiceDto> AddAsync(AddVehicleCategoryServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddVehicleCategoryServiceDto, AddVehicleCategoryRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehicleCategoryRepositoryDto, VehicleCategoryServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehicleCategoryListServiceDto> GetAllAsync(VehicleCategoryQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<VehicleCategoryQueryServiceDto,VehicleCategoryQueryRepositoryDto>(queryDto);    
        return mapper.Map<VehicleCategoryListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehicleCategoryServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<VehicleCategoryRepositoryDto, VehicleCategoryServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehicleCategoryServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateVehicleCategoryServiceDto, UpdateVehicleCategoryRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}