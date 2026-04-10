using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Announcements;
using KFAEmployeePortal.Application.Attendance;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Contracts;
using KFAEmployeePortal.Application.Documents;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Application.Exit;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Cases;
using KFAEmployeePortal.Application.Tasks;
using KFAEmployeePortal.Application.Training;
using KFAEmployeePortal.Application.Transfers;
using KFAEmployeePortal.Infrastructure.Auditing;
using KFAEmployeePortal.Infrastructure.Data;
using KFAEmployeePortal.Infrastructure.Documents;
using KFAEmployeePortal.Infrastructure.Identity;
using KFAEmployeePortal.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
    options.Conventions.AllowAnonymousToPage("/Account/ForgotPassword");
});

builder.Services.Configure<AdminBootstrapOptions>(builder.Configuration.GetSection(AdminBootstrapOptions.SectionName));
builder.Services.Configure<FileStorageOptions>(builder.Configuration.GetSection(FileStorageOptions.SectionName));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("MySql");
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)));
});

builder.Services.AddScoped<KFAEmployeePortal.Application.Data.IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = false;
        options.Password.RequiredLength = 10;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "KFAEmployeePortal.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(10);
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PolicyNames.CanViewEmployees, p => p.RequireRole(RoleNames.Employee, RoleNames.Supervisor, RoleNames.HROfficer, RoleNames.HRManager, RoleNames.PayrollOfficer, RoleNames.Auditor, RoleNames.Administrator, RoleNames.Executive));
    options.AddPolicy(PolicyNames.CanManageEmployees, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanApproveLeaveAsSupervisor, p => p.RequireRole(RoleNames.Supervisor, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanApproveLeaveAsHr, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageDocuments, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator, RoleNames.Auditor));
    options.AddPolicy(PolicyNames.CanViewAuditLogs, p => p.RequireRole(RoleNames.Auditor, RoleNames.Administrator, RoleNames.HRManager));
    options.AddPolicy(PolicyNames.CanAdminister, p => p.RequireRole(RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanAccessAdminArea, p => p.RequireRole(RoleNames.Administrator, RoleNames.HROfficer, RoleNames.HRManager));

    options.AddPolicy(PolicyNames.CanManageAnnouncements, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageTasks, p => p.RequireRole(RoleNames.Supervisor, RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageAttendance, p => p.RequireRole(RoleNames.Supervisor, RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageContracts, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageTraining, p => p.RequireRole(RoleNames.TrainingCoordinator, RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageTransfers, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageExit, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanManageCases, p => p.RequireRole(RoleNames.HROfficer, RoleNames.HRManager, RoleNames.Auditor, RoleNames.Administrator));
    options.AddPolicy(PolicyNames.CanViewReports, p => p.RequireRole(RoleNames.Supervisor, RoleNames.HROfficer, RoleNames.HRManager, RoleNames.PayrollOfficer, RoleNames.Auditor, RoleNames.Administrator, RoleNames.Executive));
});

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILeaveService, LeaveService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IAuditLogger, EfAuditLogger>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<ITrainingService, TrainingService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IExitService, ExitService>();
builder.Services.AddScoped<ICaseService, CaseService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var adminOptions = scope.ServiceProvider.GetRequiredService<IOptions<AdminBootstrapOptions>>().Value;
    await SeedData.SeedRolesAsync(roleManager);
    await SeedData.SeedAdminAsync(userManager, adminOptions);
    await SeedData.SeedReferenceDataAsync(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseResponseCompression();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; font-src 'self'; connect-src 'self'";
    await next();
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

public partial class Program
{
}
