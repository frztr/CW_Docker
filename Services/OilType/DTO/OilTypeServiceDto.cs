
namespace Global;
public class OilTypeServiceDto
{
    public short Id { get; set; }
	public string Name { get; set; }
	public short FuelTypeId { get; set; }
	public FuelTypeServiceDto FuelType { get; set; }
}