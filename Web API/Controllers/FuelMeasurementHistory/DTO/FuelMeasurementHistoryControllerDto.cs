
namespace Global;
public class FuelMeasurementHistoryControllerDto
{
    public int Id { get; set; }
	public decimal Volume { get; set; }
	public DateTime MeasurementDate { get; set; }
	public int VehicleId { get; set; }
	public VehicleControllerDto Vehicle { get; set; }
}