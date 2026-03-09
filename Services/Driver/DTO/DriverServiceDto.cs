
namespace Global;
public class DriverServiceDto
{
    public short UserId { get; set; }
	public long DriverLicense { get; set; }
	public short Experience { get; set; }
	public UserServiceDto User { get; set; }
}