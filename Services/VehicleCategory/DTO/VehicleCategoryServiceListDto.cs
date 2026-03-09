
namespace Global;
public class VehicleCategoryListServiceDto
{
    public IEnumerable<VehicleCategoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}