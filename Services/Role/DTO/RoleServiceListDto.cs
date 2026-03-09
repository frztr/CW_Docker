
namespace Global;
public class RoleListServiceDto
{
    public IEnumerable<RoleServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}