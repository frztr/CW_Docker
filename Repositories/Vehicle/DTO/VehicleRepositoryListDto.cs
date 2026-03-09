
namespace Global;
public class VehicleListRepositoryDto
{
    public IEnumerable<VehicleRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}