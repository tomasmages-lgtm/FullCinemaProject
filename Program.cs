using CinemaWebApplication.DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens.Experimental;
using CinemaWebAppliation.Models;
using System.Text;
using CinemaWebApplication.Settings;
using CinemaWebApplication.Services;
using CinemaWebApplication.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

/*
for DataBaseConnection  
*/


// default scheme in add identity is cookie authentication scheme
// but we want to use jwt bearer authentication scheme so we need to add it in add identity method
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    /* Default Identity options in Password*/
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true; // add unique email requirement the users email confirmation must be true to login
    options.Lockout.MaxFailedAccessAttempts = 5; // add lockout requirement
    /*
    Identity Add Counter to Calc Number of Failed Attempts to Login and Lock the User Account for 5 Minutes
    and when you call checkpassword from sign in Manager you must add lockOutOnFaliure true in method
    to create and calc this counter depending on the number from settings
    */
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // add lockout time requirement
    options.SignIn.RequireConfirmedEmail = true; // add email confirmation requirement bec its default is false 
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    /*
    JwtBearerDefaults => static class in AspNetCore  include const string AuthenticationScheme ->"Bearer" 
    */
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

    // Add JWT Bearer
}).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]!)),
    };
});

//builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"))
// --> do binding only if there exists any error (Mising Properties in binding will be (default))

builder.Services.AddOptions<EmailSettings>()
    .Bind(builder.Configuration.GetSection("EmailSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<TokenSettings>()
    .Bind(builder.Configuration.GetSection("JWT"))
    .ValidateDataAnnotations()
    .ValidateOnStart();


//Registerations
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, EmailService>();
//builder.Services.AddScoped<IAccessTokenService, AccessTokenService>();
builder.Services.AddScoped<IAccessTokenService, AccessTokenService>();



builder.Services.AddAuthorization();
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseAuthentication(); // add authentication middleware to the pipeline before authorization middleware
app.UseAuthorization();

app.MapControllers();

app.Run();
