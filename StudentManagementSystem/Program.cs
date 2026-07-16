using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization();
builder.Services.AddSession();
builder.Services.AddDbContext<ApplicationDbContext>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("secondDb")));
builder.Services.AddIdentity<Users, IdentityRole>(option =>
{
    option.Password.RequiredLength = 8;
    option.Password.RequireNonAlphanumeric = true;
    option.Password.RequireUppercase = true;
    option.Password.RequireLowercase = true;
    option.Password.RequireDigit = true;
    option.User.RequireUniqueEmail = true;
    option.SignIn.RequireConfirmedPhoneNumber = false;
    option.SignIn.RequireConfirmedEmail = false;
    option.SignIn.RequireConfirmedAccount = false;

}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// create scope for access service
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Users>>();
        string[] ar = {  "Admin", "Teacher","Student" };
        foreach (var r in ar)
        {
            var roleExists = await roleManager.RoleExistsAsync(r);
            if (roleExists == false)
            {
                await roleManager.CreateAsync(new IdentityRole(r));
            }
        }
        string UserEmail = "dhruvizala423@gmail.com";
        string Password = "Dhruvi@3012";
        var userExists = await userManager.FindByEmailAsync(UserEmail);
        if (userExists == null)
        {
            Users newUser = new Users()
            {
                UserName = UserEmail,
                Email = UserEmail,
                EmailConfirmed = false
            };
            var res = await userManager.CreateAsync(newUser, Password);
            if (res.Succeeded)
            {

                await userManager.AddToRoleAsync(newUser, "Admin");
            }
        }


    }
    catch (Exception ex)
    {
        Console.Write(ex.Message);
    }
}


app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
