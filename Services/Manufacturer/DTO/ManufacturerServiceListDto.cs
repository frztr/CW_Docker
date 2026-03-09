
namespace Global;
public class ManufacturerListServiceDto
{
    public IEnumerable<ManufacturerServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}