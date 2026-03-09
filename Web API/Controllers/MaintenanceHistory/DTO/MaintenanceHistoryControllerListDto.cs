
namespace Global;
public class MaintenanceHistoryListControllerDto
{
    public IEnumerable<MaintenanceHistoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}