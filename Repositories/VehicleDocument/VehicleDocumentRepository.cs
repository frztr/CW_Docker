using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class VehicleDocumentRepository(AppDbContext db, Mapper mapper) : IVehicleDocumentRepository
{
    DbSet<VehicleDocument> set = db.Set<VehicleDocument>();

    public async Task<VehicleDocumentRepositoryDto> AddAsync(AddVehicleDocumentRepositoryDto addDto)
    {
        var entity = mapper.Map<AddVehicleDocumentRepositoryDto, VehicleDocument>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<VehicleDocument, VehicleDocumentRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<VehicleDocument>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<VehicleDocumentListRepositoryDto> GetAllAsync(VehicleDocumentQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<VehicleDocument, object>>>()
        {
            ["id"] = x => x.Id,
            ["docType.name"] = x => x.DocumentType.Name.ToLower(),
            ["vehicle.plateNumber"] = x => x.Vehicle.PlateNumber.ToLower()
        };
        var filteredSet = set
            .Include(x => x.DocumentType)
            .Include(x => x.Vehicle)
            .AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new VehicleDocumentListRepositoryDto()
        {
            Items = mapper.Map<List<VehicleDocumentRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<VehicleDocumentRepositoryDto> GetByIdAsync(int id)
    {
        var entity = await set
            .Include(x => x.DocumentType)
            .Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<VehicleDocument>(new { id });
        return mapper.Map<VehicleDocument, VehicleDocumentRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateVehicleDocumentRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<VehicleDocument>(new { Id = updateDto.Id });
        if (updateDto.DoctypeId.HasValue)
        {
            entity.DoctypeId = updateDto.DoctypeId.Value;
        }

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