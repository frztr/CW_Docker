
namespace Global;
public class VehicleDocumentControllerDto
{
    public int Id { get; set; }
	public short DoctypeId { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	
	public DocumentTypeControllerDto DocumentType { get; set; }
	public VehicleControllerDto Vehicle { get; set; }
}