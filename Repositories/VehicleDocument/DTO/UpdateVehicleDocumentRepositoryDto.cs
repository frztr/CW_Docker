
using System.ComponentModel.DataAnnotations;
namespace Global;
public class UpdateVehicleDocumentRepositoryDto
{
    [Required]
	public int Id { get; set; }
	public short? DoctypeId { get; set; }
	[StringLength(255)]
	public string? File { get; set; }
	public int? VehicleId { get; set; }
}