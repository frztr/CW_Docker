using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class VehiclePhotoService(
    IVehiclePhotoRepository repository,
    IVehicleRepository vehicleRepository,
    IFileRepository fileRepository,
    ILogger<VehiclePhotoService> logger,
    Mapper mapper) : IVehiclePhotoService
{
    public async Task<VehiclePhotoServiceDto> AddAsync(AddVehiclePhotoServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddVehiclePhotoServiceDto, AddVehiclePhotoRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            vehicleRepository.GetByIdAsync(addRepositoryDto.VehicleId));
        string file = await fileRepository.Save(addServiceDto.Photo);
        addRepositoryDto.File = file;
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehiclePhotoRepositoryDto, VehiclePhotoServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehiclePhotoListServiceDto> GetAllAsync(VehiclePhotoQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<VehiclePhotoQueryServiceDto, VehiclePhotoQueryRepositoryDto>(queryDto);
        return mapper.Map<VehiclePhotoListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehiclePhotoServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<VehiclePhotoRepositoryDto, VehiclePhotoServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehiclePhotoServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateVehiclePhotoServiceDto, UpdateVehiclePhotoRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.VehicleId.HasValue
                ? vehicleRepository.GetByIdAsync(updateDto.VehicleId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}