
namespace Global;
public class RepairConsumedSparePartListControllerDto
{
    public IEnumerable<RepairConsumedSparePartControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}