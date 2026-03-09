
namespace Global;
public class MaintenanceTypeListControllerDto
{
    public IEnumerable<MaintenanceTypeControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}