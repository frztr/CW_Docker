
namespace Global;
public class DocumentTypeListRepositoryDto
{
    public IEnumerable<DocumentTypeRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}