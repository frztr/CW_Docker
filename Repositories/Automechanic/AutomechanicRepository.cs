using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class AutomechanicRepository(AppDbContext db, Mapper mapper) : IAutomechanicRepository
{
    DbSet<Automechanic> set = db.Set<Automechanic>();

    public async Task<AutomechanicRepositoryDto> AddAsync(AddAutomechanicRepositoryDto addDto)
    {
        var entity = mapper.Map<AddAutomechanicRepositoryDto, Automechanic>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<Automechanic, AutomechanicRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.UserId == id);
        if (entity == null) throw new EntityNotFoundException<Automechanic>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<AutomechanicListRepositoryDto> GetAllAsync(AutomechanicQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<Automechanic, object>>>()
        {
            ["user.fio"] = x => x.User.Fio.ToLower(),
            ["qualification"] = x => x.Qualification.ToLower(),
        };
        var filteredSet = set
            .Include(x => x.User)
            .AsQueryable();

        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc"
                ? filteredSet.OrderBy(orderDict[queryDto.SortBy])
                : filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }

        return new AutomechanicListRepositoryDto()
        {
            Items = mapper.Map<List<AutomechanicRepositoryDto>>(
                await filteredSet.Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<AutomechanicRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == id);
        if (entity == null) throw new EntityNotFoundException<Automechanic>(new { id });
        return mapper.Map<Automechanic, AutomechanicRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateAutomechanicRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.UserId == updateDto.UserId);
        if (entity == null) throw new EntityNotFoundException<Automechanic>(new { UserId = updateDto.UserId });

        if (!String.IsNullOrEmpty(updateDto.Qualification))
        {
            entity.Qualification = updateDto.Qualification;
        }


        await db.SaveChangesAsync();
    }
}