
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace Global;
public class VehicleStatusRepository(AppDbContext db, Mapper mapper) : IVehicleStatusRepository
{ 
    DbSet<VehicleStatus> set = db.Set<VehicleStatus>();
    public async Task<VehicleStatusRepositoryDto> AddAsync(AddVehicleStatusRepositoryDto addDto)
    {  
        var entity = mapper.Map<AddVehicleStatusRepositoryDto, VehicleStatus>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<VehicleStatus,VehicleStatusRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<VehicleStatus>(new {id});
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<VehicleStatusListRepositoryDto> GetAllAsync(VehicleStatusQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<VehicleStatus, object>>>()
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
        return new VehicleStatusListRepositoryDto()
        {
            Items = mapper.Map<List<VehicleStatusRepositoryDto>>(
            await filteredSet
.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount =  filteredSet.Count()
        };
    }

    public async Task<VehicleStatusRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if(entity == null) throw new EntityNotFoundException<VehicleStatus>(new {id});
        return mapper.Map<VehicleStatus,VehicleStatusRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateVehicleStatusRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if(entity == null) throw new EntityNotFoundException<VehicleStatus>(new {Id = updateDto.Id});
		if(!String.IsNullOrEmpty(updateDto.Name)){
            entity.Name = updateDto.Name;
        }

        await db.SaveChangesAsync();
    }
}