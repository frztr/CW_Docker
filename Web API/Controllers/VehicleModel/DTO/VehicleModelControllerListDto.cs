
namespace Global;
public class VehicleModelListControllerDto
{
    public IEnumerable<VehicleModelControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}