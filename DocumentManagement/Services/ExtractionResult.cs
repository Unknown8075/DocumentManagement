namespace DocumentManagement.Services;

public class ExtractionResult
{
	public string VendorName { get; set; } = "Demo vendor";
	public string DocumentNumber { get; set; } = Guid.NewGuid().ToString();
	public DateTime DocumentDate { get; set; } = DateTime.Today;
	public decimal TotalAmount { get; set; } = 1000;
	public decimal VatAmount { get; set; } = 150;
}
