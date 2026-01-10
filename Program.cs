using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("AdapostAnimalewebContext")
    ?? throw new InvalidOperationException("Connection string 'AdapostAnimalewebContext' not found.");

builder.Services.AddDbContext<AdapostAnimalewebContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<AdapostIdentityContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AdapostIdentityContext>();

builder.Services.AddControllers();


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

builder.Services.AddRazorPages(options =>
{
  
    options.Conventions.AuthorizeFolder("/Animals");
    options.Conventions.AllowAnonymousToPage("/Animals/Index");
    options.Conventions.AllowAnonymousToPage("/Animals/Details");

    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");

    options.Conventions.AuthorizeFolder("/Categories", "AdminPolicy");

    options.Conventions.AuthorizeFolder("/Breeds", "AdminPolicy");

    options.Conventions.AuthorizeFolder("/Adoptions");
});

var app = builder.Build();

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

app.MapControllers();

app.Run();