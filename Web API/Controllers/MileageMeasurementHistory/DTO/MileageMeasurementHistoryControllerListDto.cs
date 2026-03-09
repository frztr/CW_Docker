
namespace Global;
public class MileageMeasurementHistoryListControllerDto
{
    public IEnumerable<MileageMeasurementHistoryControllerDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}