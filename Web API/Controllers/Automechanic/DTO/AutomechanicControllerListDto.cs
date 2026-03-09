
namespace Global;
public class AutomechanicListControllerDto
{
    public IEnumerable<AutomechanicControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}