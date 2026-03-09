
namespace Global;
public class VehicleStatusListRepositoryDto
{
    public IEnumerable<VehicleStatusRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}