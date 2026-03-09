
namespace Global;
public class DriverControllerDto
{
    public short UserId { get; set; }
	public long DriverLicense { get; set; }
	public short Experience { get; set; }
	public UserControllerDto User { get; set; }
}