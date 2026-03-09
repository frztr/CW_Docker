
namespace Global;
public class VehiclePhotoListControllerDto
{
    public IEnumerable<VehiclePhotoControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}