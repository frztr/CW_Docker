
namespace Global;
public class ManufacturerListRepositoryDto
{
    public IEnumerable<ManufacturerRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}