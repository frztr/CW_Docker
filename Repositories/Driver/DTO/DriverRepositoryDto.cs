
namespace Global;
public class DriverRepositoryDto
{
    public short UserId { get; set; }
    public UserRepositoryDto User { get; set; }
	public long DriverLicense { get; set; }
	public short Experience { get; set; }
}