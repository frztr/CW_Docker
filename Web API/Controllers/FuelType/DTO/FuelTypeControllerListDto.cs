
namespace Global;
public class FuelTypeListControllerDto
{
    public IEnumerable<FuelTypeControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}