
namespace Global;
public class VehiclePhotoListRepositoryDto
{
    public IEnumerable<VehiclePhotoRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}