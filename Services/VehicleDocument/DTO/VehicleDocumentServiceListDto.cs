
namespace Global;
public class VehicleDocumentListServiceDto
{
    public IEnumerable<VehicleDocumentServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}