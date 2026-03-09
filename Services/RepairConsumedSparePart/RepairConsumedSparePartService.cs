
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class RepairConsumedSparePartService(IRepairConsumedSparePartRepository repository,
IRepairHistoryRepository repairHistoryRepository,
ISparePartRepository sparePartRepository,
ILogger<RepairConsumedSparePartService> logger,
Mapper mapper) : IRepairConsumedSparePartService
{
    public async Task<RepairConsumedSparePartServiceDto> AddAsync(AddRepairConsumedSparePartServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddRepairConsumedSparePartServiceDto, AddRepairConsumedSparePartRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        repairHistoryRepository.GetByIdAsync(addRepositoryDto.RepairId),
		sparePartRepository.GetByIdAsync(addRepositoryDto.SparePartId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<RepairConsumedSparePartRepositoryDto, RepairConsumedSparePartServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<RepairConsumedSparePartListServiceDto> GetAllAsync(RepairConsumedSparePartQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<RepairConsumedSparePartQueryServiceDto,RepairConsumedSparePartQueryRepositoryDto>(queryDto);    
        return mapper.Map<RepairConsumedSparePartListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<RepairConsumedSparePartServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<RepairConsumedSparePartRepositoryDto, RepairConsumedSparePartServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateRepairConsumedSparePartServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateRepairConsumedSparePartServiceDto, UpdateRepairConsumedSparePartRepositoryDto>(updateDto);
        await Task.WhenAll(
        updateDto.RepairId.HasValue ? repairHistoryRepository.GetByIdAsync(updateDto.RepairId.Value) : Task.CompletedTask,
		updateDto.SparePartId.HasValue ? sparePartRepository.GetByIdAsync(updateDto.SparePartId.Value) : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}