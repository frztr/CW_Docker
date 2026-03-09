
namespace Global;
public class VehiclePhotoControllerDto
{
    public int Id { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	
	public VehicleControllerDto Vehicle { get; set; }
}