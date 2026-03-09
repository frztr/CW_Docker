
namespace Global;
public class RepairConsumedSparePartListServiceDto
{
    public IEnumerable<RepairConsumedSparePartServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}