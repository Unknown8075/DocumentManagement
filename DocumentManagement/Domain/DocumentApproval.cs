namespace DocumentManagement.Domain;

public class DocumentApproval
{
	public Guid Id { get; set; }

	public Guid DocumentId { get; set; }

	public Document Document { get; set; } = null!;

	public int Step { get; set; }

	public bool IsApproved { get; set; }

	public DateTime PerformedAt { get; set; }

	public Guid PerformedById { get; set; }
}

