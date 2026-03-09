
using AutoMapper;
namespace Global;

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
public class AutomechanicService(IAutomechanicRepository repository,
IRoleRepository roleRepository,
IUserRepository userRepository,
ILogger<AutomechanicService> logger,
Mapper mapper) : IAutomechanicService
{
    public async Task<AutomechanicServiceDto> AddAsync(AddAutomechanicServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
       
        var addRepositoryDto = mapper.Map<AddAutomechanicServiceDto, AddAutomechanicRepositoryDto>(addServiceDto);
        
        var roles = await roleRepository.GetAllAsync(new RoleQueryRepositoryDto());
        var automechanicRole = roles.Items.FirstOrDefault(x => x.Name == "automechanic");

        
        var addUserDto = mapper.Map<AddAutomechanicServiceDto, AddUserRepositoryDto>(addServiceDto);

        addUserDto.RoleId = automechanicRole.Id;
        addUserDto.PasswordHash = Convert.ToHexString(
            MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(addServiceDto.Password))
        );
        var userDto = await userRepository.AddAsync(addUserDto);

        addRepositoryDto.UserId = userDto.Id;

        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        
        return mapper.Map<AutomechanicRepositoryDto, AutomechanicServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<AutomechanicListServiceDto> GetAllAsync(AutomechanicQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<AutomechanicQueryServiceDto,AutomechanicQueryRepositoryDto>(queryDto);    
        return mapper.Map<AutomechanicListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<AutomechanicServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<AutomechanicRepositoryDto, AutomechanicServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateAutomechanicServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateAutomechanicServiceDto, UpdateAutomechanicRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}