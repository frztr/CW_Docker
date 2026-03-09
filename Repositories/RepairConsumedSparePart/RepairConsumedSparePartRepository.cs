using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class RepairConsumedSparePartRepository(AppDbContext db, Mapper mapper) : IRepairConsumedSparePartRepository
{
    DbSet<RepairConsumedSparePart> set = db.Set<RepairConsumedSparePart>();

    public async Task<RepairConsumedSparePartRepositoryDto> AddAsync(AddRepairConsumedSparePartRepositoryDto addDto)
    {
        var entity = mapper.Map<AddRepairConsumedSparePartRepositoryDto, RepairConsumedSparePart>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<RepairConsumedSparePart, RepairConsumedSparePartRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<RepairConsumedSparePart>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<RepairConsumedSparePartListRepositoryDto> GetAllAsync(
        RepairConsumedSparePartQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<RepairConsumedSparePart, object>>>()
        {
            ["id"] = x => x.Id,
            ["repairHistory.id"] = x => x.RepairHistory.Id,
            ["sparePart.name"] = x => x.SparePart.Name.ToLower(),
            ["partCount"] =  x => x.PartCount
        };
        var filteredSet = set
            .Include(x => x.RepairHistory)
            .Include(x => x.SparePart).AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new RepairConsumedSparePartListRepositoryDto()
        {
            Items = mapper.Map<List<RepairConsumedSparePartRepositoryDto>>(
                await filteredSet 
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<RepairConsumedSparePartRepositoryDto> GetByIdAsync(int id)
    {
        var entity = await set
            .Include(x => x.RepairHistory)
            .Include(x => x.SparePart)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<RepairConsumedSparePart>(new { id });
        return mapper.Map<RepairConsumedSparePart, RepairConsumedSparePartRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateRepairConsumedSparePartRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<RepairConsumedSparePart>(new { Id = updateDto.Id });
        if (updateDto.RepairId.HasValue)
        {
            entity.RepairId = updateDto.RepairId.Value;
        }

        if (updateDto.SparePartId.HasValue)
        {
            entity.SparePartId = updateDto.SparePartId.Value;
        }

        if (updateDto.PartCount.HasValue)
        {
            entity.PartCount = updateDto.PartCount.Value;
        }

        await db.SaveChangesAsync();
    }
}