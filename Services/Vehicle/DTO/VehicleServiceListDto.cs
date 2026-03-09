
namespace Global;
public class VehicleListServiceDto
{
    public IEnumerable<VehicleServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}