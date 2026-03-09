
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class ManufacturerService(IManufacturerRepository repository,
Mapper mapper,
ILogger<ManufacturerService> logger) : IManufacturerService
{
    public async Task<ManufacturerServiceDto> AddAsync(AddManufacturerServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddManufacturerServiceDto, AddManufacturerRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<ManufacturerRepositoryDto, ManufacturerServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<ManufacturerListServiceDto> GetAllAsync(ManufacturerQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<ManufacturerQueryServiceDto,ManufacturerQueryRepositoryDto>(queryDto);    
        return mapper.Map<ManufacturerListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<ManufacturerServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<ManufacturerRepositoryDto, ManufacturerServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateManufacturerServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateManufacturerServiceDto, UpdateManufacturerRepositoryDto>(updateDto);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}