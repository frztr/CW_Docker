
namespace Global;
public class UserRepositoryDto
{
    public short Id { get; set; }
	public string Login { get; set; }
	public string Fio { get; set; }
	public short RoleId { get; set; }
	public RoleRepositoryDto Role { get; set; }
}