using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Areas.Identity.Data;
using Proiect_SalaFitness.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<Proiect_SalaFitnessContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Proiect_SalaFitnessContext")
        ?? throw new InvalidOperationException("Connection string 'Proiect_SalaFitnessContext' not found.")
    ));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Proiect_SalaFitnessContext")
        ?? throw new InvalidOperationException("Connection string 'Proiect_SalaFitnessContext' not found.")
    ));


builder.Services
    .AddIdentity<Proiect_SalaFitnessUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();



builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

builder.Services.AddRazorPages(options =>
{
    
    options.Conventions.AllowAnonymousToPage("/MembershipPlans/Index");
    options.Conventions.AllowAnonymousToPage("/MembershipPlans/Details");

    
    options.Conventions.AuthorizePage("/MembershipPlans/Create", "AdminOnly");
    options.Conventions.AuthorizePage("/MembershipPlans/Edit", "AdminOnly");
    options.Conventions.AuthorizePage("/MembershipPlans/Delete", "AdminOnly");

    options.Conventions.AllowAnonymousToFolder("/ClassSessions");
    options.Conventions.AllowAnonymousToFolder("/Trainers");
    options.Conventions.AllowAnonymousToFolder("/MembershipPlans");

   
    options.Conventions.AuthorizeFolder("/Bookings");

    
    options.Conventions.AuthorizeFolder("/Members", "AdminOnly");

  
    options.Conventions.AllowAnonymousToPage("/Index");
    options.Conventions.AllowAnonymousToPage("/Privacy");
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Proiect_SalaFitnessUser>>();

    
    string[] roles = { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

  
    var adminEmail = "admin@sala.ro";
    var adminPassword = "Admin123!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new Proiect_SalaFitnessUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(adminUser, adminPassword);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else
    {
        
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();  
app.UseAuthorization();

app.MapRazorPages();

app.Run();

