
namespace Global;
public class FuelTypeListServiceDto
{
    public IEnumerable<FuelTypeServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}