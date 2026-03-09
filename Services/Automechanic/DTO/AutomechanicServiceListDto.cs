
namespace Global;
public class AutomechanicListServiceDto
{
    public IEnumerable<AutomechanicServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}