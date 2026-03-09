using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class ManufacturerRepository(AppDbContext db, Mapper mapper) : IManufacturerRepository
{
    DbSet<Manufacturer> set = db.Set<Manufacturer>();

    public async Task<ManufacturerRepositoryDto> AddAsync(AddManufacturerRepositoryDto addDto)
    {
        var entity = mapper.Map<AddManufacturerRepositoryDto, Manufacturer>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<Manufacturer, ManufacturerRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<Manufacturer>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<ManufacturerListRepositoryDto> GetAllAsync(ManufacturerQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<Manufacturer, object>>>()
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
        return new ManufacturerListRepositoryDto()
        {
            Items = mapper.Map<List<ManufacturerRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<ManufacturerRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<Manufacturer>(new { id });
        return mapper.Map<Manufacturer, ManufacturerRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateManufacturerRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<Manufacturer>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Name))
        {
            entity.Name = updateDto.Name;
        }

        await db.SaveChangesAsync();
    }
}