
namespace Global;
public class DriverListControllerDto
{
    public IEnumerable<DriverControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}