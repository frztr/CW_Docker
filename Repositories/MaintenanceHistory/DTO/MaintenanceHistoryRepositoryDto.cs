
namespace Global;
public class MaintenanceHistoryRepositoryDto
{
    public int Id { get; set; }
	public DateTime Date { get; set; }
	public int VehicleId { get; set; }
	public short MaintenanceTypeId { get; set; }
	public string CompletedWork { get; set; }
	public short AutomechanicId { get; set; }
	
	public VehicleRepositoryDto Vehicle { get; set; }
	public MaintenanceTypeRepositoryDto MaintenanceType { get; set; }
	public AutomechanicRepositoryDto Automechanic { get; set; }
}