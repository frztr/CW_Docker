
namespace Global;
public class VehiclePhotoRepositoryDto
{
    public int Id { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	public VehicleRepositoryDto Vehicle { get; set; }
}