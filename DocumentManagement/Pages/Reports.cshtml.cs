using DocumentManagement.Domain;
using DocumentManagement.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace DocumentManagement.Pages;
public class ReportsModel : PageModel
{
	private readonly AppDbContext _db;

	public ReportsModel(AppDbContext db)
	{
		_db = db;
	}

	[BindProperty(SupportsGet = true)]
	public DateTime? From { get; set; }

	[BindProperty(SupportsGet = true)]
	public DateTime? To { get; set; }

	[BindProperty(SupportsGet = true)]
	public string? Vendor { get; set; }

	[BindProperty(SupportsGet = true)]
	public DocumentStatus? Status { get; set; }

	public List<Document> Results { get; set; } = new();

	public async Task OnGet()
	{
		var query = _db.Documents.AsQueryable();

		if (From.HasValue)
			query = query.Where(x => x.DocumentDate >= From.Value);

		if (To.HasValue)
			query = query.Where(x => x.DocumentDate <= To.Value);

		if (!string.IsNullOrWhiteSpace(Vendor))
			query = query.Where(x => x.VendorName.Contains(Vendor));

		if (Status.HasValue)
			query = query.Where(x => x.Status == Status);

		Results = await query
			.OrderByDescending(x => x.DocumentDate)
			.ToListAsync();
	}

	// Spend summary
	public decimal TotalSpend => Results.Sum(x => x.TotalAmount);

	// VAT summary
	public decimal TotalVat => Results.Sum(x => x.VatAmount);
}
