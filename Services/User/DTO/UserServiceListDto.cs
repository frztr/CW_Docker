
namespace Global;
public class UserListServiceDto
{
    public IEnumerable<UserServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}