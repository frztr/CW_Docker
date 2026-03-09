using AutoMapper;

namespace Global;

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

public class DriverService(
    IDriverRepository repository,
    IRoleRepository roleRepository,
    IUserRepository userRepository,
    ILogger<DriverService> logger,
    Mapper mapper) : IDriverService
{
    public async Task<DriverServiceDto> AddAsync(AddDriverServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug, "Add()");

        var addRepositoryDto = mapper.Map<AddDriverServiceDto, AddDriverRepositoryDto>(addServiceDto);

        var roles = await roleRepository.GetAllAsync(new RoleQueryRepositoryDto());
        var driverRole = roles.Items.FirstOrDefault(x => x.Name == "driver");


        var addUserDto = mapper.Map<AddDriverServiceDto, AddUserRepositoryDto>(addServiceDto);

        addUserDto.RoleId = driverRole.Id;
        addUserDto.PasswordHash = Convert.ToHexString(
            MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(addServiceDto.Password))
        );
        var userDto = await userRepository.AddAsync(addUserDto);

        addRepositoryDto.UserId = userDto.Id;

        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<DriverRepositoryDto, DriverServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug, "Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<DriverListServiceDto> GetAllAsync(DriverQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug, "GetAll()");
        var dto = mapper.Map<DriverQueryServiceDto, DriverQueryRepositoryDto>(queryDto);
        return mapper.Map<DriverListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<DriverServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug, "GetById()");
        return mapper.Map<DriverRepositoryDto, DriverServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateDriverServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug, "Update()");
        var updateRepositoryDto = mapper.Map<UpdateDriverServiceDto, UpdateDriverRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}