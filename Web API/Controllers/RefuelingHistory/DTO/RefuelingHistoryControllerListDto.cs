
namespace Global;
public class RefuelingHistoryListControllerDto
{
    public IEnumerable<RefuelingHistoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}