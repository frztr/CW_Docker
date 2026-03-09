
namespace Global;
public class MaintenanceTypeListRepositoryDto
{
    public IEnumerable<MaintenanceTypeRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}