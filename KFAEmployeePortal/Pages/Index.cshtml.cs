using Microsoft.AspNetCore.Mvc.RazorPages;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Announcements;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Application.Tasks;
using KFAEmployeePortal.Domain.Announcements;
using KFAEmployeePortal.Domain.Tasks;
using System.Security.Claims;

namespace KFAEmployeePortal.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IEmployeeService employees;
        private readonly ILeaveService leave;
        private readonly IAnnouncementService announcements;
        private readonly ITaskService tasks;
        private readonly ICurrentUserService currentUser;

        public IndexModel(IEmployeeService employees, ILeaveService leave, IAnnouncementService announcements, ITaskService tasks, ICurrentUserService currentUser)
        {
            this.employees = employees;
            this.leave = leave;
            this.announcements = announcements;
            this.tasks = tasks;
            this.currentUser = currentUser;
        }

        public int EmployeeCount { get; private set; }
        public int MyLeaveCount { get; private set; }
        public int PendingApprovalsCount { get; private set; }
        public IReadOnlyList<Announcement> LatestAnnouncements { get; private set; } = Array.Empty<Announcement>();
        public IReadOnlyList<TaskItem> MyTasks { get; private set; } = Array.Empty<TaskItem>();

        public async Task OnGetAsync()
        {
            var list = await employees.SearchAsync(new EmployeeSearchQuery(Search: null, OrganizationUnitId: null, EmploymentType: null));
            EmployeeCount = list.Count;

            var userId = currentUser.GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                MyLeaveCount = 0;
                PendingApprovalsCount = 0;
                return;
            }

            var my = await leave.ListMineAsync(userId);
            MyLeaveCount = my.Count;

            var sup = await leave.ListToApproveSupervisorAsync(userId);
            PendingApprovalsCount = sup.Count;

            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct().ToList();
            LatestAnnouncements = await announcements.ListLatestForRolesAsync(roles, take: 5);
            MyTasks = await tasks.ListMineAsync(userId, take: 5);
        }
    }
}
