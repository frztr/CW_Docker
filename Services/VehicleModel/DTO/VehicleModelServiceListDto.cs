
namespace Global;
public class VehicleModelListServiceDto
{
    public IEnumerable<VehicleModelServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}