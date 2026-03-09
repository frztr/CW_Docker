
namespace Global;
public class RepairConsumedSparePartControllerDto
{
    public int Id { get; set; }
	public int RepairId { get; set; }
	public int SparePartId { get; set; }
	public int PartCount { get; set; }
	
	public RepairHistoryControllerDto Repair { get; set; }
	public SparePartControllerDto SparePart { get; set; }
}