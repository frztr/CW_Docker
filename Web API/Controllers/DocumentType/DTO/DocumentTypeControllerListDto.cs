
namespace Global;
public class DocumentTypeListControllerDto
{
    public IEnumerable<DocumentTypeControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}