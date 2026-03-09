
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class SparePartService(ISparePartRepository repository,
Mapper mapper,
ILogger<SparePartService> logger) : ISparePartService
{
    public async Task<SparePartServiceDto> AddAsync(AddSparePartServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddSparePartServiceDto, AddSparePartRepositoryDto>(addServiceDto);
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<SparePartRepositoryDto, SparePartServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<SparePartListServiceDto> GetAllAsync(SparePartQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<SparePartQueryServiceDto,SparePartQueryRepositoryDto>(queryDto);    
        return mapper.Map<SparePartListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<SparePartServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<SparePartRepositoryDto, SparePartServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateSparePartServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateSparePartServiceDto, UpdateSparePartRepositoryDto>(updateDto);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}