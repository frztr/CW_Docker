using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class VehicleDocumentService(
    IVehicleDocumentRepository repository,
    IDocumentTypeRepository documentTypeRepository,
    IVehicleRepository vehicleRepository,
    IFileRepository fileRepository,
    ILogger<VehicleDocumentService> logger,
    Mapper mapper) : IVehicleDocumentService
{
    public async Task<VehicleDocumentServiceDto> AddAsync(AddVehicleDocumentServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddVehicleDocumentServiceDto, AddVehicleDocumentRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            documentTypeRepository.GetByIdAsync(addRepositoryDto.DoctypeId),
            vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId));
        string file = await fileRepository.Save(addServiceDto.File);
        addRepositoryDto.File = file;
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehicleDocumentRepositoryDto, VehicleDocumentServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehicleDocumentListServiceDto> GetAllAsync(VehicleDocumentQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<VehicleDocumentQueryServiceDto, VehicleDocumentQueryRepositoryDto>(queryDto);
        return mapper.Map<VehicleDocumentListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehicleDocumentServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<VehicleDocumentRepositoryDto, VehicleDocumentServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehicleDocumentServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        
        var updateRepositoryDto =
            mapper.Map<UpdateVehicleDocumentServiceDto, UpdateVehicleDocumentRepositoryDto>(updateDto);
        if (updateDto.File != null)
        {
            string file = await fileRepository.Save(updateDto.File);
            updateRepositoryDto.File = file;
        }

        await Task.WhenAll(
            updateDto.DoctypeId.HasValue
                ? documentTypeRepository.GetByIdAsync(updateDto.DoctypeId.Value)
                : Task.CompletedTask,
            updateDto.VehicleId.HasValue
                ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}