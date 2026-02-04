using DocumentManagement.Domain;
using DocumentManagement.Infrastructure;
using DocumentManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace DocumentManagement.Pages;

public class UploadModel : PageModel
{
	private readonly AppDbContext _db;
	private readonly IDocumentExtractionService _extract;

	public UploadModel(AppDbContext db, IDocumentExtractionService extract)
	{
		_db = db;
		_extract = extract;
	}

	[BindProperty]
	public IFormFile UploadFile { get; set; } = null!;


	[BindProperty]
	public DocumentType Type { get; set; }

	[BindProperty]
	public ExtractionResult? Extraction { get; set; }

	public async Task<IActionResult> OnPost()
	{
		if (UploadFile == null || UploadFile.Length == 0)
		{
			ModelState.AddModelError("", "Please select a file.");
			return Page();
		}

		Extraction = await _extract.ExtractAsync(UploadFile.OpenReadStream());
		return Page();
	}

	public async Task<IActionResult> OnPostSubmit()
	{
		if (UploadFile == null || UploadFile.Length == 0)
		{
			ModelState.AddModelError("", "Please select a file.");
			return Page();
		}

		Extraction = await _extract.ExtractAsync(UploadFile.OpenReadStream());

		if (Extraction == null)
		{
			ModelState.AddModelError("", "Could not extract document data.");
			return Page();
		}

		var invoiceMatch = await _db.Documents
			.AnyAsync(x => x.DocumentNumber == Extraction.DocumentNumber);

		var vendorAmountMatch = await _db.Documents
			.AnyAsync(x =>
				x.VendorName == Extraction.VendorName &&
				x.TotalAmount == Extraction.TotalAmount);

		if (invoiceMatch || vendorAmountMatch)
		{
			ModelState.AddModelError("", "Possible duplicate detected (Invoice number or Vendor + Amount match).");
			return Page();
		}

		var document = new Document
		{
			Id = Guid.NewGuid(),
			DocumentNumber = Extraction.DocumentNumber,
			VendorName = Extraction.VendorName,
			TotalAmount = Extraction.TotalAmount,
			VatAmount = Extraction.VatAmount,
			DocumentDate = Extraction.DocumentDate,
			Status = DocumentStatus.Pending
		};

		_db.Documents.Add(document);
		await _db.SaveChangesAsync();

		return RedirectToPage("/Approvals");
	}
}