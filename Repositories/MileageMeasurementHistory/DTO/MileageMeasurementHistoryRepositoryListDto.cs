
namespace Global;
public class MileageMeasurementHistoryListRepositoryDto
{
    public IEnumerable<MileageMeasurementHistoryRepositoryDto> Items { get; set; }
    
    public long TotalCount { get; set; }
}