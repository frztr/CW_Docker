using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class VehiclePhotoRepository(AppDbContext db, Mapper mapper) : IVehiclePhotoRepository
{
    DbSet<VehiclePhoto> set = db.Set<VehiclePhoto>();

    public async Task<VehiclePhotoRepositoryDto> AddAsync(AddVehiclePhotoRepositoryDto addDto)
    {
        var entity = mapper.Map<AddVehiclePhotoRepositoryDto, VehiclePhoto>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<VehiclePhoto, VehiclePhotoRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<VehiclePhoto>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<VehiclePhotoListRepositoryDto> GetAllAsync(VehiclePhotoQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<VehiclePhoto, object>>>()
        {
            ["id"] = x => x.Id,
            ["vehicle.plateNumber"] = x => x.Vehicle.PlateNumber.ToLower()
        };
        var filteredSet = set.Include(x => x.Vehicle).AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc"
                ? filteredSet.OrderBy(orderDict[queryDto.SortBy])
                : filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }

        return new VehiclePhotoListRepositoryDto()
        {
            Items = mapper.Map<List<VehiclePhotoRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<VehiclePhotoRepositoryDto> GetByIdAsync(int id)
    {
        var entity = await set.Include(x => x.Vehicle).FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<VehiclePhoto>(new { id });
        return mapper.Map<VehiclePhoto, VehiclePhotoRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateVehiclePhotoRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<VehiclePhoto>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.File))
        {
            entity.File = updateDto.File;
        }

        if (updateDto.VehicleId.HasValue)
        {
            entity.VehicleId = updateDto.VehicleId.Value;
        }

        await db.SaveChangesAsync();
    }
}