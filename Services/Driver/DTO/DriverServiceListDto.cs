
namespace Global;
public class DriverListServiceDto
{
    public IEnumerable<DriverServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}