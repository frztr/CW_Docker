
namespace Global;
public class RepairHistoryListControllerDto
{
    public IEnumerable<RepairHistoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}