
namespace Global;
public class RepairHistoryServiceDto
{
    public int Id { get; set; }
	public int VehicleId { get; set; }
	public DateTime DatetimeBegin { get; set; }
	public DateTime? DatetimeEnd { get; set; }
	public string CompletedWork { get; set; }
	public decimal? Price { get; set; }
	public long? ServicestationTinNumber { get; set; }
	public short? AutomechanicId { get; set; }
	
	public VehicleServiceDto Vehicle { get; set; }
	public AutomechanicServiceDto Automechanic { get; set; }
}