using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class SparePartRepository(AppDbContext db, Mapper mapper) : ISparePartRepository
{
    DbSet<SparePart> set = db.Set<SparePart>();

    public async Task<SparePartRepositoryDto> AddAsync(AddSparePartRepositoryDto addDto)
    {
        var entity = mapper.Map<AddSparePartRepositoryDto, SparePart>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<SparePart, SparePartRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<SparePart>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<SparePartListRepositoryDto> GetAllAsync(SparePartQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<SparePart, object>>>()
        {
            ["id"] = x => x.Id,
            ["name"] = x => x.Name.ToLower(),
            ["countLeft"] = x => x.CountLeft
        };
        var filteredSet = set.AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new SparePartListRepositoryDto()
        {
            Items = mapper.Map<List<SparePartRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<SparePartRepositoryDto> GetByIdAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<SparePart>(new { id });
        return mapper.Map<SparePart, SparePartRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateSparePartRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<SparePart>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Name))
        {
            entity.Name = updateDto.Name;
        }

        if (updateDto.CountLeft.HasValue)
        {
            entity.CountLeft = updateDto.CountLeft.Value;
        }

        await db.SaveChangesAsync();
    }
}