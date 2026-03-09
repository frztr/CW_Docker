
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AutoMapper;
using Microsoft.Extensions.Logging;
namespace Global;
public class UserService(IUserRepository repository, ILogger<UserService> logger, Mapper mapper) : IUserService
{
    public async Task<UserServiceDto> AddAsync(AddUserServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddUserServiceDto, AddUserRepositoryDto>(addServiceDto);
        addRepositoryDto.PasswordHash = Convert.ToHexString(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(addServiceDto.Password))).ToLower();
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<UserRepositoryDto, UserServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<UserListServiceDto> GetAllAsync(UserQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<UserQueryServiceDto,UserQueryRepositoryDto>(queryDto);    
        return mapper.Map<UserListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<UserServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<UserRepositoryDto, UserServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateUserServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateUserServiceDto, UpdateUserRepositoryDto>(updateDto);
        await repository.UpdateAsync(updateRepositoryDto);
    }
    
    public async Task<UserLoginResultServiceDto> Login(UserLoginServiceDto loginDto)
    {
        logger.Log(LogLevel.Debug,"Login()");
        var passwordHash = Convert.ToHexString(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password))).ToLower();
        var credentials = await repository.Login(new UserLoginRepositoryDto(){
            Login = loginDto.Login,
            PasswordHash = passwordHash
        });
        var claims = new List<Claim> {
                new Claim("id", credentials.Id.ToString()),
                new Claim(ClaimTypes.Name, credentials.Login),
                new Claim(ClaimTypes.Role, credentials.RoleName)
                };
        var jwt = new JwtSecurityToken(
                issuer: AppConfig.ISSUER,
                audience: AppConfig.AUDIENCE,
                claims: claims,
                expires: DateTime.UtcNow.Add(TimeSpan.FromDays(90)),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppConfig.KEY)), SecurityAlgorithms.HmacSha256));

        return new UserLoginResultServiceDto(){
            Token = new JwtSecurityTokenHandler().WriteToken(jwt)
        };
    }
}