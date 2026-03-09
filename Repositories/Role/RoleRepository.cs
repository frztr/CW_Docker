
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace Global;
public class RoleRepository(AppDbContext db, Mapper mapper) : IRoleRepository
{ 
    DbSet<Role> set = db.Set<Role>();
    public async Task<RoleRepositoryDto> AddAsync(AddRoleRepositoryDto addDto)
    {  
        var entity = mapper.Map<AddRoleRepositoryDto, Role>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<Role,RoleRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<Role>(new {id});
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<RoleListRepositoryDto> GetAllAsync(RoleQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<Role, object>>>()
        {
            ["id"] = x => x.Id,
            ["name"] = x => x.Name.ToLower(),
        };
        var filteredSet = set.AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new RoleListRepositoryDto()
        {
            Items = mapper.Map<List<RoleRepositoryDto>>(
            await filteredSet
.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<RoleRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<Role>(new {id});
        return mapper.Map<Role,RoleRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateRoleRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if(entity == null) throw new EntityNotFoundException<Role>(new {Id = updateDto.Id});
		if(!String.IsNullOrEmpty(updateDto.Name)){
            entity.Name = updateDto.Name;
        }

        await db.SaveChangesAsync();
    }
}