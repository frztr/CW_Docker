
namespace Global;
public class VehicleStatusListServiceDto
{
    public IEnumerable<VehicleStatusServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}