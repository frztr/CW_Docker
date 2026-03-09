
namespace Global;
public class RoleListControllerDto
{
    public IEnumerable<RoleControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}