using DocumentManagement.Domain;
using DocumentManagement.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace DocumentManagement.Pages;
public class ApprovalsModel : PageModel
{
	private readonly AppDbContext _db;

	public ApprovalsModel(AppDbContext db)
	{
		_db = db;
	}

	public IList<Document> Documents { get; set; } = new List<Document>();

	[BindProperty(SupportsGet = true)]
	public UserRole Role { get; set; }

	public async Task OnGet()
	{
		Documents = await _db.Documents
			.Where(d => d.Status == DocumentStatus.Pending)
			.OrderBy(d => d.CreatedAt)
			.ToListAsync();
	}

	 public async Task<IActionResult> OnPostApprove(Guid id)
	{
		var document = await _db.Documents
			.Include(x => x.Approvals)
			.FirstOrDefaultAsync(x => x.Id == id);

		if (document == null)
			return RedirectToPage();

		var expectedStep = Role switch
		{
			UserRole.Reviewer => 1,
			UserRole.Manager => 2,
			UserRole.Finance => 3,
			UserRole.Admin => 3,
			_ => 0
		};

		var approval = document.Approvals
			.FirstOrDefault(x => x.Step == expectedStep && !x.IsApproved);

		if (approval == null)
			return RedirectToPage(new { role = Role });

		approval.IsApproved = true;
		approval.PerformedAt = DateTime.UtcNow;

		// IMPORTANT
		approval.PerformedById = Guid.Empty;

		if (expectedStep == 3)
		{
			document.Status = DocumentStatus.Approved;
		}

		await _db.SaveChangesAsync();

		return RedirectToPage(new { role = Role });
	}


	public async Task<IActionResult> OnPostReject(Guid id)
	{
		var doc = await _db.Documents.FindAsync(id);

		if (doc == null)
			return RedirectToPage();

		doc.Status = DocumentStatus.Rejected;

		_db.DocumentApprovals.Add(new DocumentApproval
		{
			Id = Guid.NewGuid(),
			DocumentId = doc.Id,
			Step = doc.CurrentStep,
			IsApproved = false,
			PerformedAt = DateTime.UtcNow
		});

		await _db.SaveChangesAsync();

		return RedirectToPage(new { role = Role });
	}
}
