using Badger;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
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



var db = new MockDb();

db.Database.EnsureCreated();
var userservice = new UserService(db);
var secure = new VerySecure();

builder.Services.AddKeyedSingleton<UserService>("userservice",userservice);
builder.Services.AddKeyedSingleton<VerySecure>("secureservice",secure);
builder.Services.AddTransient<Badger.AuthMittelware>();

var UserEntity = new UserEntity()
{
  Email="test@mail.com",
  Name="testname",
  PW_Hash=secure.HashPassword("testname","Passwort"),
  Role=Role.User
};

if (! await userservice.Contains(UserEntity.Email))
{
    Console.WriteLine("Test user Does not exist!");
    await userservice.CreateAsync(UserEntity);
}




var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapControllers();
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appbuilder =>
{
    appbuilder.UseMiddleware<AuthMittelware>();
});


app.Run();
