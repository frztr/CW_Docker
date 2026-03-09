
namespace Global;
public class VehicleDocumentRepositoryDto
{
    public int Id { get; set; }
	public short DoctypeId { get; set; }
	public string File { get; set; }
	public int VehicleId { get; set; }
	public DocumentTypeRepositoryDto DocumentType { get; set; }
	public VehicleRepositoryDto Vehicle { get; set; }
}