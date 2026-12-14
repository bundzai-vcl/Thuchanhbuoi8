
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Lấy chuỗi kết nối Database
var connectionString = builder.Configuration.GetConnectionString("Bai8_MovieEFCoreContext")
    ?? throw new InvalidOperationException("Connection string not found.");

// 2. Đăng ký DbContext
builder.Services.AddDbContext<Bai8_MovieEFCoreContext>(options =>
    options.UseSqlServer(connectionString));

// 3. Đăng ký Identity (có phân quyền Role)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<Bai8_MovieEFCoreContext>()
    .AddDefaultTokenProviders();

// 4. Cấu hình đường dẫn Login và AccessDenied
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// 5. Đăng ký MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 6. Cấu hình HTTP Request Pipeline
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    // 1. Tạo 2 Role: Admin và User
    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(
                new IdentityRole(roleName));
        }
    }

    // 2. Tìm tài khoản Admin
    var adminUser = await userManager.FindByEmailAsync(
        "admin@example.com");

    // 3. Nếu chưa có thì tạo tài khoản Admin
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = "admin@example.com",
            Email = "admin@example.com"
        };

        var result = await userManager.CreateAsync(
            adminUser, "Admin@123");

        if (!result.Succeeded)
        {
            throw new Exception(string.Join("; ",
                result.Errors.Select(e => e.Description)));
        }
    }

    // 4. Đảm bảo tài khoản có quyền Admin
    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

app.Run();
