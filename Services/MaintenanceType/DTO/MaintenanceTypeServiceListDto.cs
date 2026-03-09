
namespace Global;
public class MaintenanceTypeListServiceDto
{
    public IEnumerable<MaintenanceTypeServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}