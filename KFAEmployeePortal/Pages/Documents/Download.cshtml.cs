using KFAEmployeePortal.Application.Documents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Documents;

public sealed class DownloadModel : PageModel
{
    private readonly IDocumentService documents;

    public DownloadModel(IDocumentService documents)
    {
        this.documents = documents;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var (record, content) = await documents.DownloadAsync(id);
        return File(content, "application/octet-stream", record.OriginalFileName);
    }
}

