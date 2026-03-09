
namespace Global;
public class DriverListRepositoryDto
{
    public IEnumerable<DriverRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}