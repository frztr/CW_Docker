
namespace Global;
public class VehicleListControllerDto
{
    public IEnumerable<VehicleControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}