
namespace Global;
public class RepairHistoryListRepositoryDto
{
    public IEnumerable<RepairHistoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}