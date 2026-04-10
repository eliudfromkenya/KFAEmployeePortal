using Microsoft.AspNetCore.Mvc.RazorPages;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Application.Leave;

namespace KFAEmployeePortal.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IEmployeeService employees;
        private readonly ILeaveService leave;
        private readonly ICurrentUserService currentUser;

        public IndexModel(IEmployeeService employees, ILeaveService leave, ICurrentUserService currentUser)
        {
            this.employees = employees;
            this.leave = leave;
            this.currentUser = currentUser;
        }

        public int EmployeeCount { get; private set; }
        public int MyLeaveCount { get; private set; }
        public int PendingApprovalsCount { get; private set; }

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
        }
    }
}
