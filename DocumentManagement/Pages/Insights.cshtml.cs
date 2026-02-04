using DocumentManagement.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class InsightsModel : PageModel
{
	private readonly AppDbContext _db;

	public InsightsModel(AppDbContext db)
	{
		_db = db;
	}

	public decimal AverageInvoiceValue { get; set; }
	public string TopVendor { get; set; } = "";

	public async Task OnGet()
	{
		if (await _db.Documents.AnyAsync())
		{
			AverageInvoiceValue = await _db.Documents.AverageAsync(x => x.TotalAmount);

			TopVendor = await _db.Documents
				.GroupBy(x => x.VendorName)
				.OrderByDescending(g => g.Count())
				.Select(g => g.Key)
				.FirstAsync();
		}
	}
}
