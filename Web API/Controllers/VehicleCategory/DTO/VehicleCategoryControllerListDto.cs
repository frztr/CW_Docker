
namespace Global;
public class VehicleCategoryListControllerDto
{
    public IEnumerable<VehicleCategoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}