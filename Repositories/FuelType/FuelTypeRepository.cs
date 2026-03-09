
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace Global;
public class FuelTypeRepository(AppDbContext db, Mapper mapper) : IFuelTypeRepository
{ 
    DbSet<FuelType> set = db.Set<FuelType>();
    public async Task<FuelTypeRepositoryDto> AddAsync(AddFuelTypeRepositoryDto addDto)
    {  
        var entity = mapper.Map<AddFuelTypeRepositoryDto, FuelType>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<FuelType,FuelTypeRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<FuelType>(new {id});
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<FuelTypeListRepositoryDto> GetAllAsync(FuelTypeQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<FuelType, object>>>()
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
        return new FuelTypeListRepositoryDto()
        {
            Items = mapper.Map<List<FuelTypeRepositoryDto>>(
            await filteredSet
.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<FuelTypeRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<FuelType>(new {id});
        return mapper.Map<FuelType,FuelTypeRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateFuelTypeRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if(entity == null) throw new EntityNotFoundException<FuelType>(new {Id = updateDto.Id});
		if(!String.IsNullOrEmpty(updateDto.Name)){
            entity.Name = updateDto.Name;
        }


        await db.SaveChangesAsync();
    }
}