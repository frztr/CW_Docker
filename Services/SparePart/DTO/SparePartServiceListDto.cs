
namespace Global;
public class SparePartListServiceDto
{
    public IEnumerable<SparePartServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}