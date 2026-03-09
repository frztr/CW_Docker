
namespace Global;
public class UserListControllerDto
{
    public IEnumerable<UserControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}