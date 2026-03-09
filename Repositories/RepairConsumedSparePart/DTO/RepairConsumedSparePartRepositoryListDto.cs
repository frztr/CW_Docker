
namespace Global;
public class RepairConsumedSparePartListRepositoryDto
{
    public IEnumerable<RepairConsumedSparePartRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}