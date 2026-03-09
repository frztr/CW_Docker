
namespace Global;
public class OilTypeListRepositoryDto
{
    public IEnumerable<OilTypeRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}