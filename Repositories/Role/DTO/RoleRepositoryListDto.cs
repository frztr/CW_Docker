
namespace Global;
public class RoleListRepositoryDto
{
    public IEnumerable<RoleRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}