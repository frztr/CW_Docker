
namespace Global;
public class UserControllerDto
{
    public short Id { get; set; }
	public string Login { get; set; }
	public string Fio { get; set; }
	public short RoleId { get; set; }
	public RoleControllerDto Role { get; set; }
}