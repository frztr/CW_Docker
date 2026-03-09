
namespace Global;
public class RefuelingHistoryListRepositoryDto
{
    public IEnumerable<RefuelingHistoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}