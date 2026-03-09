
namespace Global;
public class SparePartListControllerDto
{
    public IEnumerable<SparePartControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}