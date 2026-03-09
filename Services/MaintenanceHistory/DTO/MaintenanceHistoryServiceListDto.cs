
namespace Global;
public class MaintenanceHistoryListServiceDto
{
    public IEnumerable<MaintenanceHistoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}