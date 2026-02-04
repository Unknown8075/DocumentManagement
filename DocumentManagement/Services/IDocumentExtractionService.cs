namespace DocumentManagement.Services;

public interface IDocumentExtractionService
{
	Task<ExtractionResult> ExtractAsync(Stream file);
}
