
namespace Global;
public class VehicleDocumentServiceDto
{
    public int Id { get; set; }
	public short DoctypeId { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	
	public DocumentTypeServiceDto DocumentType { get; set; }
	public VehicleServiceDto Vehicle { get; set; }
}