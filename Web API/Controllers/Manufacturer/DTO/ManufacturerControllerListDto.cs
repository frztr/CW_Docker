
namespace Global;
public class ManufacturerListControllerDto
{
    public IEnumerable<ManufacturerControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}