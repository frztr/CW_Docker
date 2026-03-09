
namespace Global;
public class AutomechanicListRepositoryDto
{
    public IEnumerable<AutomechanicRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}