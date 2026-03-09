
namespace Global;
public class FuelMeasurementHistoryListControllerDto
{
    public IEnumerable<FuelMeasurementHistoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}