namespace DocumentManagement.Domain;

public class Document
{
	public Guid Id { get; set; }

	public DocumentType Type { get; set; }

	public string VendorName { get; set; } = null!;
	public string DocumentNumber { get; set; } = null!;
	public DateTime DocumentDate { get; set; }

	public decimal TotalAmount { get; set; }
	public decimal VatAmount { get; set; }

	public DocumentStatus Status { get; set; }
	public int CurrentStep { get; set; }

	public DateTime CreatedAt { get; set; }

	public ICollection<DocumentApproval> Approvals { get; set; } = new List<DocumentApproval>();
}
