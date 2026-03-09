
namespace Global;
public class MaintenanceHistoryListRepositoryDto
{
    public IEnumerable<MaintenanceHistoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}