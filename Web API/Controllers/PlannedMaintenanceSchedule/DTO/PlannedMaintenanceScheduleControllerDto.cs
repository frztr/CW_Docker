
namespace Global;
public class PlannedMaintenanceScheduleControllerDto
{
    public int Id { get; set; }
	public DateTime PlannedDate { get; set; }
	public short MaintenanceTypeId { get; set; }
	public int VehicleId { get; set; }
	
	public MaintenanceTypeControllerDto MaintenanceType { get; set; }
	public VehicleControllerDto Vehicle { get; set; }
}