
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Global;
public class UpdateVehicleDocumentServiceDto
{
    [Required]
	public int Id { get; set; }
	public short? DoctypeId { get; set; }
	public IFormFile File { get; set; }
	public int? VehicleId { get; set; }
}