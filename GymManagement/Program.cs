using GymManagement.Data;
using GymManagement.MappingProfiles;
using GymManagement.Repositories;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services;
using GymManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext: Scoped = one instance per HTTP request.
// The connection string is read from appsettings.json â†’ ConnectionStrings:DefaultConnection
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Whenever a class asks for IPlanRepository, give it a PlanRepository (one per request)
builder.Services.AddScoped<IPlanRepository, PlanRepository>();

// Business logic layer: controllers talk to services, services talk to repositories
builder.Services.AddScoped<IPlanService, PlanService>();

builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();

// Member photos on disk (Uploads/ folder, outside wwwroot)
builder.Services.AddScoped<IAttachmentService, AttachmentService>();

// AutoMapper (v13+ has DI built in): registers IMapper with the mapping profiles
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MemberProfile>());

var app = builder.Build();

// Seed data (plans.json) - only fills empty tables, safe on every start
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    DbSeeder.Seed(context, logger);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Dates and numbers in English (e.g. "Wednesday, 9 Dec 2026", "1,800")
// whatever the language of the Windows machine is
app.UseRequestLocalization("en-US");

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

