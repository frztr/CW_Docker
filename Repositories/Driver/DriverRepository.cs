using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class DriverRepository(AppDbContext db, Mapper mapper) : IDriverRepository
{
    DbSet<Driver> set = db.Set<Driver>();

    public async Task<DriverRepositoryDto> AddAsync(AddDriverRepositoryDto addDto)
    {
        var entity = mapper.Map<AddDriverRepositoryDto, Driver>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<Driver, DriverRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.UserId == id);
        if (entity == null) throw new EntityNotFoundException<Driver>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<DriverListRepositoryDto> GetAllAsync(DriverQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<Driver, object>>>()
        {
            ["user.fio"] = x => x.User.Fio.ToLower(),
            ["driverLicense"] = x => x.DriverLicense
        };
        var filteredSet = set.Include(x => x.User).AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new DriverListRepositoryDto()
        {
            Items = mapper.Map<List<DriverRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<DriverRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == id);
        if (entity == null) throw new EntityNotFoundException<Driver>(new { id });
        return mapper.Map<Driver, DriverRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateDriverRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.UserId == updateDto.UserId);
        if (entity == null) throw new EntityNotFoundException<Driver>(new { UserId = updateDto.UserId });

        if (updateDto.DriverLicense.HasValue)
        {
            entity.DriverLicense = updateDto.DriverLicense.Value;
        }

        if (updateDto.Experience.HasValue)
        {
            entity.Experience = updateDto.Experience.Value;
        }

        await db.SaveChangesAsync();
    }
}