using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class UserRepository(AppDbContext db, Mapper mapper)
    : IUserRepository
{
    DbSet<User> set = db.Set<User>();

    public async Task<UserRepositoryDto> AddAsync(AddUserRepositoryDto addDto)
    {
        var entity = mapper.Map<AddUserRepositoryDto, User>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<User, UserRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<User>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<UserListRepositoryDto> GetAllAsync(UserQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<User, object>>>()
        {
            ["id"] = x => x.Id,
            ["login"] = x => x.Login.ToLower(),
            ["fio"] = x => x.Fio.ToLower(),
            ["role.name"] = x => x.Role.Name.ToLower()
        };
        var filteredSet = set.Include(x => x.Role).AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc"
                ? filteredSet.OrderBy(orderDict[queryDto.SortBy])
                : filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }

        return new UserListRepositoryDto()
        {
            Items = mapper.Map<List<UserRepositoryDto>>(
                await filteredSet.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<UserRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.Include(x => x.Role).FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<User>(new { id });
        return mapper.Map<User, UserRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateUserRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<User>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Login))
        {
            entity.Login = updateDto.Login;
        }

        if (!String.IsNullOrEmpty(updateDto.Fio))
        {
            entity.Fio = updateDto.Fio;
        }

        if (!String.IsNullOrEmpty(updateDto.PasswordHash))
        {
            entity.PasswordHash = updateDto.PasswordHash;
        }

        if (updateDto.RoleId.HasValue)
        {
            entity.RoleId = updateDto.RoleId.Value;
        }


        await db.SaveChangesAsync();
    }

    public async Task<UserLoginResultRepositoryDto> Login(UserLoginRepositoryDto loginDto)
    {
        var entity = await set.Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Login == loginDto.Login && x.PasswordHash == loginDto.PasswordHash);
        if (entity == null) throw new BadLoginException();
        var resultDto = mapper.Map<User, UserLoginResultRepositoryDto>(entity);
        resultDto.RoleName = entity.Role.Name;
        return resultDto;
    }
}