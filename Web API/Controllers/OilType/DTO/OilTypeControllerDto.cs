
namespace Global;
public class OilTypeControllerDto
{
    public short Id { get; set; }
	public string Name { get; set; }
	public short FuelTypeId { get; set; }
	
	public FuelTypeControllerDto FuelType { get; set; }
}