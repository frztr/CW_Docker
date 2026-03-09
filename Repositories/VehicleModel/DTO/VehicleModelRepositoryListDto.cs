
namespace Global;
public class VehicleModelListRepositoryDto
{
    public IEnumerable<VehicleModelRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}