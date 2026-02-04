using DocumentManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Infrastructure;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	public DbSet<Document> Documents => Set<Document>();
	public DbSet<DocumentApproval> DocumentApprovals => Set<DocumentApproval>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Document>()
			.HasIndex(x => x.DocumentNumber);

		modelBuilder.Entity<Document>()
			.HasIndex(x => new { x.VendorName, x.TotalAmount });
		
		modelBuilder.Entity<Document>()
			.Property(x => x.TotalAmount)
			.HasPrecision(18, 2);

		modelBuilder.Entity<Document>()
			.Property(x => x.VatAmount)
			.HasPrecision(18, 2);
	}
}
