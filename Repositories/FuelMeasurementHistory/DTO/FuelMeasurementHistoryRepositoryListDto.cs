
namespace Global;
public class FuelMeasurementHistoryListRepositoryDto
{
    public IEnumerable<FuelMeasurementHistoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}