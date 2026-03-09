
namespace Global;
public class OilTypeListServiceDto
{
    public IEnumerable<OilTypeServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}