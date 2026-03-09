
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace Global;
public class VehicleCategoryRepository(AppDbContext db, Mapper mapper) : IVehicleCategoryRepository
{ 
    DbSet<VehicleCategory> set = db.Set<VehicleCategory>();
    public async Task<VehicleCategoryRepositoryDto> AddAsync(AddVehicleCategoryRepositoryDto addDto)
    {  
        var entity = mapper.Map<AddVehicleCategoryRepositoryDto, VehicleCategory>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<VehicleCategory,VehicleCategoryRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<VehicleCategory>(new {id});
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<VehicleCategoryListRepositoryDto> GetAllAsync(VehicleCategoryQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<VehicleCategory, object>>>()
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
        return new VehicleCategoryListRepositoryDto()
        {
            Items = mapper.Map<List<VehicleCategoryRepositoryDto>>(
            await filteredSet
.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<VehicleCategoryRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<VehicleCategory>(new {id});
        return mapper.Map<VehicleCategory,VehicleCategoryRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateVehicleCategoryRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if(entity == null) throw new EntityNotFoundException<VehicleCategory>(new {Id = updateDto.Id});
		if(!String.IsNullOrEmpty(updateDto.Name)){
            entity.Name = updateDto.Name;
        }

        await db.SaveChangesAsync();
    }
}