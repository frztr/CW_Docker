using AutoMapper;

namespace Global;

using Microsoft.Extensions.Logging;

public class RoleService(
    IRoleRepository repository,
    ILogger<RoleService> logger,
    Mapper mapper) : IRoleService
{
    public async Task<RoleServiceDto> AddAsync(AddRoleServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");
        var addRepositoryDto = mapper.Map<AddRoleServiceDto, AddRoleRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);

        return mapper.Map<RoleRepositoryDto, RoleServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<RoleListServiceDto> GetAllAsync(RoleQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<RoleQueryServiceDto, RoleQueryRepositoryDto>(queryDto);
        return mapper.Map<RoleListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<RoleServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<RoleRepositoryDto, RoleServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateRoleServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateRoleServiceDto, UpdateRoleRepositoryDto>(updateDto);
        await repository.UpdateAsync(updateRepositoryDto);
    }
}