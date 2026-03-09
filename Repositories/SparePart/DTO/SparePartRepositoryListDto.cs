
namespace Global;
public class SparePartListRepositoryDto
{
    public IEnumerable<SparePartRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}