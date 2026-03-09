
namespace Global;
public class VehiclePhotoListServiceDto
{
    public IEnumerable<VehiclePhotoServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}