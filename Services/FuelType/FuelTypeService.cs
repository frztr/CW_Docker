
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class FuelTypeService(IFuelTypeRepository repository,

ILogger<FuelTypeService> logger,
Mapper mapper) : IFuelTypeService
{
    public async Task<FuelTypeServiceDto> AddAsync(AddFuelTypeServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddFuelTypeServiceDto, AddFuelTypeRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<FuelTypeRepositoryDto, FuelTypeServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<FuelTypeListServiceDto> GetAllAsync(FuelTypeQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<FuelTypeQueryServiceDto,FuelTypeQueryRepositoryDto>(queryDto);    
        return mapper.Map<FuelTypeListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<FuelTypeServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<FuelTypeRepositoryDto, FuelTypeServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateFuelTypeServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateFuelTypeServiceDto, UpdateFuelTypeRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}