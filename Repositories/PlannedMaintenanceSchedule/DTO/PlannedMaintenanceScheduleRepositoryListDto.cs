
namespace Global;
public class PlannedMaintenanceScheduleListRepositoryDto
{
    public IEnumerable<PlannedMaintenanceScheduleRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}