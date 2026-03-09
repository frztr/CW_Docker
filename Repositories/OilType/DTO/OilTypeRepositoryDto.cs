
namespace Global;
public class OilTypeRepositoryDto
{
    public short Id { get; set; }
	public string Name { get; set; }
	public short FuelTypeId { get; set; }
	public FuelTypeRepositoryDto FuelType { get; set; }
}