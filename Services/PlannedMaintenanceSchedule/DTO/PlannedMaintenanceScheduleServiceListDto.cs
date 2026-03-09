
namespace Global;
public class PlannedMaintenanceScheduleListServiceDto
{
    public IEnumerable<PlannedMaintenanceScheduleServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}