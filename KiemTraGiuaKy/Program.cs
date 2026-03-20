using KiemTraGiuaKy.Data;
using KiemTraGiuaKy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var dbContext = services.GetRequiredService<ApplicationDbContext>();

    string[] roles = { "Admin", "Student" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var adminEmail = "admin@example.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,  
        };

        var result = await userManager.CreateAsync(adminUser, "Admin@123456");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
        else
        {
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"Lỗi tạo admin: {error.Description}");
            }
        }
    }

    if (!await dbContext.Categories.AnyAsync())
    {
        dbContext.Categories.AddRange(
            new Category { Name = "Lập trình" },
            new Category { Name = "Thiết kế" },
            new Category { Name = "Kinh doanh" },
            new Category { Name = "Ngoại ngữ" },
            new Category { Name = "Kỹ năng mềm" }
        );
        await dbContext.SaveChangesAsync();
    }

    if (!await dbContext.Courses.AnyAsync())
    {
        dbContext.Courses.AddRange(
            new Course
            {
                Name = "Lập trình Web với ASP.NET Core",
                Credits = 4,
                Lecturer = "Nguyễn Văn A",
                Image = "https://via.placeholder.com/300x200?text=ASPNET",
                CategoryId = 1
            },
            new Course
            {
                Name = "Thiết kế UI/UX cơ bản",
                Credits = 3,
                Lecturer = "Trần Thị B",
                Image = "https://via.placeholder.com/300x200?text=UIUX",
                CategoryId = 2
            },
            new Course
            {
                Name = "Tiếng Anh giao tiếp",
                Credits = 2,
                Lecturer = "Lê Văn C",
                Image = "https://via.placeholder.com/300x200?text=English",
                CategoryId = 4
            }
        );
        await dbContext.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "admin/{controller=Admin}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
