using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Tasks;
using KFAEmployeePortal.Domain.Tasks;
using KFAEmployeePortal.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Admin;

[Authorize(Policy = PolicyNames.CanManageTasks)]
public sealed class TasksModel : PageModel
{
    private readonly ITaskService tasks;
    private readonly UserManager<ApplicationUser> users;

    public TasksModel(ITaskService tasks, UserManager<ApplicationUser> users)
    {
        this.tasks = tasks;
        this.users = users;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<TaskItem> All { get; private set; } = Array.Empty<TaskItem>();

    public async Task OnGetAsync()
    {
        All = await tasks.ListAllAsync(200);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await OnGetAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await users.FindByNameAsync(Input.UserName);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "User not found.");
            return Page();
        }

        var due = Input.DueDate.HasValue ? DateOnly.FromDateTime(Input.DueDate.Value) : (DateOnly?)null;
        await tasks.CreateAsync(
            new TaskCreateRequest(
                Title: Input.Title,
                Description: Input.Description,
                DueDate: due,
                OwnerUserId: user.Id,
                OwnerUserName: user.UserName ?? user.Id
            )
        );

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostInProgressAsync(Guid id)
    {
        await tasks.UpdateStatusAsync(new TaskUpdateStatusRequest(id, TaskItemStatus.InProgress));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDoneAsync(Guid id)
    {
        await tasks.UpdateStatusAsync(new TaskUpdateStatusRequest(id, TaskItemStatus.Done));
        return RedirectToPage();
    }

    public sealed class InputModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
