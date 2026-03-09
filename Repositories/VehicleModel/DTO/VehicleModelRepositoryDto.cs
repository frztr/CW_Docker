
namespace Global;
public class VehicleModelRepositoryDto
{
    public int Id { get; set; }
	public string Name { get; set; }
	public short ManufacturerId { get; set; }
	public short VehicleCategoryId { get; set; }
	public short Power { get; set; }
	public short FuelTypeId { get; set; }
	public int LoadCapacity { get; set; }
	
	public ManufacturerRepositoryDto Manufacturer { get; set; }
	public VehicleCategoryRepositoryDto VehicleCategory { get; set; }
	public FuelTypeRepositoryDto FuelType { get; set; }
}