
using AutoMapper;
namespace Global;
using Microsoft.Extensions.Logging;
public class DocumentTypeService(IDocumentTypeRepository repository,
Mapper mapper,
ILogger<DocumentTypeService> logger) : IDocumentTypeService
{
    public async Task<DocumentTypeServiceDto> AddAsync(AddDocumentTypeServiceDto addServiceDto)
    {
        logger.Log(LogLevel.Debug,"Add()");
        var addRepositoryDto = mapper.Map<AddDocumentTypeServiceDto, AddDocumentTypeRepositoryDto>(addServiceDto);
        await Task.WhenAll(
        );
        var entityRepositoryDto = await repository.AddAsync(addRepositoryDto);
        return mapper.Map<DocumentTypeRepositoryDto, DocumentTypeServiceDto>(entityRepositoryDto);
    }

    public async Task DeleteAsync(short id)
    {
        logger.Log(LogLevel.Debug,"Delete()");
        await repository.DeleteAsync(id);
    }

    public async Task<DocumentTypeListServiceDto> GetAllAsync(DocumentTypeQueryServiceDto queryDto)
    {
        logger.Log(LogLevel.Debug,"GetAll()");
        var dto = mapper.Map<DocumentTypeQueryServiceDto,DocumentTypeQueryRepositoryDto>(queryDto);    
        return mapper.Map<DocumentTypeListServiceDto>(await repository.GetAllAsync(dto));
    }

    public async Task<DocumentTypeServiceDto> GetByIdAsync(short id)
    {
        logger.Log(LogLevel.Debug,"GetById()");
        return mapper.Map<DocumentTypeRepositoryDto, DocumentTypeServiceDto>(await repository.GetByIdAsync(id));
    }

    public async Task UpdateAsync(UpdateDocumentTypeServiceDto updateDto)
    {
        logger.Log(LogLevel.Debug,"Update()");
        var updateRepositoryDto = mapper.Map<UpdateDocumentTypeServiceDto, UpdateDocumentTypeRepositoryDto>(updateDto);
        await Task.WhenAll(
        );
        await repository.UpdateAsync(updateRepositoryDto);
    }
}