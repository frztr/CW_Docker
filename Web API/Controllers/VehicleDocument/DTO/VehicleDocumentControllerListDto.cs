
namespace Global;
public class VehicleDocumentListControllerDto
{
    public IEnumerable<VehicleDocumentControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}