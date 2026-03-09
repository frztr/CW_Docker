
namespace Global;
public class PlannedMaintenanceScheduleListControllerDto
{
    public IEnumerable<PlannedMaintenanceScheduleControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}