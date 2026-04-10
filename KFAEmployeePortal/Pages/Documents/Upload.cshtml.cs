using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Documents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Documents;

public sealed class UploadModel : PageModel
{
    private readonly IAppDbContext db;
    private readonly IDocumentService documents;

    public UploadModel(IAppDbContext db, IDocumentService documents)
    {
        this.db = db;
        this.documents = documents;
    }

    public List<SelectListItem> EmployeeOptions { get; private set; } = new();

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public async Task OnGetAsync()
    {
        EmployeeOptions = await db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new SelectListItem($"{e.FullName} ({e.PayrollNo})", e.Id.ToString()))
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await OnGetAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var maxBytes = 15L * 1024 * 1024;
        if (Input.File.Length <= 0 || Input.File.Length > maxBytes)
        {
            ModelState.AddModelError(string.Empty, "File size must be between 1 byte and 15 MB.");
            return Page();
        }

        var ext = Path.GetExtension(Input.File.FileName).ToLowerInvariant();
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".png", ".jpg", ".jpeg", ".txt"
        };

        if (!allowed.Contains(ext))
        {
            ModelState.AddModelError(string.Empty, "File type is not allowed.");
            return Page();
        }

        await using var stream = Input.File.OpenReadStream();
        var record = await documents.UploadAsync(
            new DocumentUploadRequest(
                EmployeeId: Input.EmployeeId,
                Category: Input.Category.Trim(),
                ConfidentialityLevel: Input.ConfidentialityLevel,
                FileName: Input.File.FileName,
                Content: stream
            )
        );

        return RedirectToPage("/Documents/Index", new { employeeId = record.EmployeeId });
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [MaxLength(64)]
        public string Category { get; set; } = "General";

        [Required]
        public string ConfidentialityLevel { get; set; } = "General";

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}

