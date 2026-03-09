
namespace Global;
public class VehicleCategoryListRepositoryDto
{
    public IEnumerable<VehicleCategoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}