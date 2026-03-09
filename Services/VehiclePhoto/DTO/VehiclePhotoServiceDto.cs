
namespace Global;
public class VehiclePhotoServiceDto
{
    public int Id { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	public VehicleServiceDto Vehicle { get; set; }
}