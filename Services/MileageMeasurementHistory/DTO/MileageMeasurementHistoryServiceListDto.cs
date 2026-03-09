
namespace Global;
public class MileageMeasurementHistoryListServiceDto
{
    public IEnumerable<MileageMeasurementHistoryServiceDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}