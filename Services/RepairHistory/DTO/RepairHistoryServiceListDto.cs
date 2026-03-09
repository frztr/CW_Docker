
namespace Global;
public class RepairHistoryListServiceDto
{
    public IEnumerable<RepairHistoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}