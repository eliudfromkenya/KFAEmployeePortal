using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Documents;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Application.Common;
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
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(10);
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
});

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILeaveService, LeaveService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IAuditLogger, EfAuditLogger>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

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

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
