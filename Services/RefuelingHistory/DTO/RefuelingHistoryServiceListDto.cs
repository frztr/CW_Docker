
namespace Global;
public class RefuelingHistoryListServiceDto
{
    public IEnumerable<RefuelingHistoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}