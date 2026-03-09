
namespace Global;
public class FuelMeasurementHistoryListServiceDto
{
    public IEnumerable<FuelMeasurementHistoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}