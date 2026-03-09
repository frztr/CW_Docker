
namespace Global;
public class UserListRepositoryDto
{
    public IEnumerable<UserRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}