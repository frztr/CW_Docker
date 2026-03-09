
namespace Global;
public class UserServiceDto
{
    public short Id { get; set; }
	public string Login { get; set; }
	public string Fio { get; set; }
	public short RoleId { get; set; }
	public RoleServiceDto Role { get; set; }
}