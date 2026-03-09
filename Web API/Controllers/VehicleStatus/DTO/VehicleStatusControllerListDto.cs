
namespace Global;
public class VehicleStatusListControllerDto
{
    public IEnumerable<VehicleStatusControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}