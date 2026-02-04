namespace DocumentManagement.Services;

public class FakeExtractionService : IDocumentExtractionService
{
	public Task<ExtractionResult> ExtractAsync(Stream file)
	{
		return Task.FromResult(new ExtractionResult());
	}
}
