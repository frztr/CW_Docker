using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class OilTypeService(
    IOilTypeRepository repository,
    IFuelTypeRepository fuelTypeRepository,
    ILogger<OilTypeService> logger,
    Mapper mapper) : IOilTypeService
{
    public async Task<OilTypeServiceDto> AddAsync(AddOilTypeServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddOilTypeServiceDto, AddOilTypeRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            fuelTypeRepository.GetByIdAsync(addRepositoryDto.FuelTypeId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<OilTypeRepositoryDto, OilTypeServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<OilTypeListServiceDto> GetAllAsync(OilTypeQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<OilTypeQueryServiceDto, OilTypeQueryRepositoryDto>(queryDto);
        return mapper.Map<OilTypeListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<OilTypeServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<OilTypeRepositoryDto, OilTypeServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateOilTypeServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateOilTypeServiceDto, UpdateOilTypeRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.FuelTypeId.HasValue
                ? fuelTypeRepository.GetByIdAsync(updateDto.FuelTypeId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}