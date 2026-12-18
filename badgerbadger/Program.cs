using Badger;
using Badger.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
[assembly: ApiController]

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultForbidScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie();

if (builder.Environment.IsEnvironment("Testing"))
{
    Console.WriteLine("Using In Memory db for testing");
    builder.Services.AddDbContext<MockDb>(options =>
    {
        options.UseInMemoryDatabase("Data Source=:Memory");
    });
}
else
{
    Console.WriteLine($"Using Sqlite db");
    var dbpath = System.IO.Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"test.db");
    var sqlbuilder = new SqliteConnectionStringBuilder();
    sqlbuilder.DataSource = dbpath;
    builder.Services.AddDbContext<MockDb>(options =>
    {
        options.UseSqlite(sqlbuilder.ConnectionString);
    });
}




builder.Services.AddScoped<MockDb>();

builder.Services.AddScoped<CategoryRepo>();
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<AuditRepo>();
builder.Services.AddScoped<AuditService>();

builder.Services.AddScoped<DepartmentRepo>();


builder.Services.AddScoped<VerySecure>();
builder.Services.AddTransient<AuthMittelware>();
builder.Services.AddTransient<ErrorMiddleware>();






var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (!builder.Environment.IsEnvironment("Testing"))
{
    var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<MockDb>();
    db.Database.Migrate();

}




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapControllers();
app.UseWhen(context => true, appbuilder =>
{
    appbuilder.UseMiddleware<ErrorMiddleware>();
});
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appbuilder =>
{
    appbuilder.UseMiddleware<AuthMittelware>();
});


app.Run();
