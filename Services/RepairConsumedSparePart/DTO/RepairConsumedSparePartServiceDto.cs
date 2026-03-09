
namespace Global;
public class RepairConsumedSparePartServiceDto
{
    public int Id { get; set; }
	public int RepairId { get; set; }
	public int SparePartId { get; set; }
	public int PartCount { get; set; }
	
	public RepairHistoryServiceDto Repair { get; set; }
	public SparePartServiceDto SparePart { get; set; }
}