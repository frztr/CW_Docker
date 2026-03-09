
namespace Global;
public class MaintenanceHistoryServiceDto
{
    public int Id { get; set; }
	public DateTime Date { get; set; }
	public int VehicleId { get; set; }
	public short MaintenanceTypeId { get; set; }
	public string CompletedWork { get; set; }
	public short AutomechanicId { get; set; }
	public VehicleServiceDto Vehicle { get; set; }
	public MaintenanceTypeServiceDto MaintenanceType { get; set; }
	public AutomechanicServiceDto Automechanic { get; set; }
}