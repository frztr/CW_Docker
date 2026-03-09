using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class VehicleModelService(
    IVehicleModelRepository repository,
    IManufacturerRepository manufacturerRepository,
    IVehicleCategoryRepository vehicleCategoryRepository,
    IFuelTypeRepository fuelTypeRepository,
    ILogger<VehicleModelService> logger,
    Mapper mapper) : IVehicleModelService
{
    public async Task<VehicleModelServiceDto> AddAsync(AddVehicleModelServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddVehicleModelServiceDto, AddVehicleModelRepositoryDto>(addServiceDto);
        await Task.WhenAll(
            manufacturerRepository.GetByIdAsync(addRepositoryDto.ManufacturerId),
            vehicleCategoryRepository.GetByIdAsync(addRepositoryDto.VehicleCategoryId),
            fuelTypeRepository.GetByIdAsync(addRepositoryDto.FuelTypeId));
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<VehicleModelRepositoryDto, VehicleModelServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(int id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<VehicleModelListServiceDto> GetAllAsync(VehicleModelQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<VehicleModelQueryServiceDto, VehicleModelQueryRepositoryDto>(queryDto);
        return mapper.Map<VehicleModelListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<VehicleModelServiceDto> GetByIdAsync(int id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<VehicleModelRepositoryDto, VehicleModelServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateVehicleModelServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateVehicleModelServiceDto, UpdateVehicleModelRepositoryDto>(updateDto);
        await Task.WhenAll(
            updateDto.ManufacturerId.HasValue
                ? manufacturerRepository.GetByIdAsync(updateDto.ManufacturerId.Value)
                : Task.CompletedTask,
            updateDto.VehicleCategoryId.HasValue
                ? vehicleCategoryRepository.GetByIdAsync(updateDto.VehicleCategoryId.Value)
                : Task.CompletedTask,
            updateDto.FuelTypeId.HasValue
                ? fuelTypeRepository.GetByIdAsync(updateDto.FuelTypeId.Value)
                : Task.CompletedTask);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}