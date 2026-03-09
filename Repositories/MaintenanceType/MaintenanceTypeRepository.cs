using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class MaintenanceTypeRepository(AppDbContext db, Mapper mapper) : IMaintenanceTypeRepository
{
    DbSet<MaintenanceType> set = db.Set<MaintenanceType>();

    public async Task<MaintenanceTypeRepositoryDto> AddAsync(AddMaintenanceTypeRepositoryDto addDto)
    {
        var entity = mapper.Map<AddMaintenanceTypeRepositoryDto, MaintenanceType>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<MaintenanceType, MaintenanceTypeRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<MaintenanceType>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<MaintenanceTypeListRepositoryDto> GetAllAsync(MaintenanceTypeQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<MaintenanceType, object>>>()
        {
            ["id"] = x => x.Id,
            ["name"] = x => x.Name.ToLower()
        };
        var filteredSet = set.AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new MaintenanceTypeListRepositoryDto()
        {
            Items = mapper.Map<List<MaintenanceTypeRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<MaintenanceTypeRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<MaintenanceType>(new { id });
        return mapper.Map<MaintenanceType, MaintenanceTypeRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateMaintenanceTypeRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<MaintenanceType>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Name))
        {
            entity.Name = updateDto.Name;
        }
        await db.SaveChangesAsync();
    }
}