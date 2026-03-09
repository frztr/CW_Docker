
namespace Global;
public class OilTypeListControllerDto
{
    public IEnumerable<OilTypeControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}