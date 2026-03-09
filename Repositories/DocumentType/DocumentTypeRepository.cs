using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class DocumentTypeRepository(AppDbContext db, Mapper mapper) : IDocumentTypeRepository
{
    DbSet<DocumentType> set = db.Set<DocumentType>();

    public async Task<DocumentTypeRepositoryDto> AddAsync(AddDocumentTypeRepositoryDto addDto)
    {
        var entity = mapper.Map<AddDocumentTypeRepositoryDto, DocumentType>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<DocumentType, DocumentTypeRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<DocumentType>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<DocumentTypeListRepositoryDto> GetAllAsync(DocumentTypeQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<DocumentType, object>>>()
        {
            ["id"] = x => x.Id,
            ["name"] = x => x.Name.ToLower()
        };
        var filteredSet = set.AsQueryable();
        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc"
                ? filteredSet.OrderBy(orderDict[queryDto.SortBy])
                : filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }
        return new DocumentTypeListRepositoryDto()
        {
            Items = mapper.Map<List<DocumentTypeRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<DocumentTypeRepositoryDto> GetByIdAsync(short id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<DocumentType>(new { id });
        return mapper.Map<DocumentType, DocumentTypeRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateDocumentTypeRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<DocumentType>(new { Id = updateDto.Id });
        if (!String.IsNullOrEmpty(updateDto.Name))
        {
            entity.Name = updateDto.Name;
        }

        await db.SaveChangesAsync();
    }
}