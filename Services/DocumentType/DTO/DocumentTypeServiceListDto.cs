
namespace Global;
public class DocumentTypeListServiceDto
{
    public IEnumerable<DocumentTypeServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}