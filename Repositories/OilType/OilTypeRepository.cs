using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class OilTypeRepository(AppDbContext db, Mapper mapper) : IOilTypeRepository
{
    DbSet<OilType> set = db.Set<OilType>();

    public async Task<OilTypeRepositoryDto> AddAsync(AddOilTypeRepositoryDto addDto)
    {
        var entity = mapper.Map<AddOilTypeRepositoryDto, OilType>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<OilType, OilTypeRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<OilType>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<OilTypeListRepositoryDto> GetAllAsync(OilTypeQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<OilType, object>>>()
        {
            ["id"] = x => x.Id,
            ["name"] = x => x.Name.ToLower(),
            ["fuelType.name"] = x => x.FuelType.Name
        };
        var filteredSet = set
            .Include(x => x.FuelType).AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc"
                ? filteredSet.OrderBy(orderDict[queryDto.SortBy])
                : filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }

        return new OilTypeListRepositoryDto()
        {
            Items = mapper.Map<List<OilTypeRepositoryDto>>(
                await filteredSet
                    .Include(x => x.FuelType)
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<OilTypeRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.Include(x => x.FuelType).FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<OilType>(new { id });
        return mapper.Map<OilType, OilTypeRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateOilTypeRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<OilType>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Name))
        {
            entity.Name = updateDto.Name;
        }

        if (updateDto.FuelTypeId.HasValue)
        {
            entity.FuelTypeId = updateDto.FuelTypeId.Value;
        }


        await db.SaveChangesAsync();
    }
}