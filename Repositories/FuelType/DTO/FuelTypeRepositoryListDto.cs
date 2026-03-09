
namespace Global;
public class FuelTypeListRepositoryDto
{
    public IEnumerable<FuelTypeRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}