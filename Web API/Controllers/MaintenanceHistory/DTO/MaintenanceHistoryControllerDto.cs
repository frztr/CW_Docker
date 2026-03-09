namespace Global;

public class MaintenanceHistoryControllerDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int VehicleId { get; set; }
    public short MaintenanceTypeId { get; set; }
    public string CompletedWork { get; set; }
    public short AutomechanicId { get; set; }

    public VehicleControllerDto Vehicle { get; set; }

    public MaintenanceTypeControllerDto MaintenanceType { get; set; }
}