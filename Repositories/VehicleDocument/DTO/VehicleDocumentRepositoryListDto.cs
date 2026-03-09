
namespace Global;
public class VehicleDocumentListRepositoryDto
{
    public IEnumerable<VehicleDocumentRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}