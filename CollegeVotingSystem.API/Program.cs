using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.Models;
using CollegeVotingSystem.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//
// ✅ Load configuration
//
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

//
// ✅ Controllers
//
builder.Services.AddControllers();

//
// ✅ Swagger
//
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//
// ✅ CORS (Frontend access)
//
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

//
// ✅ JWT AUTHENTICATION
//
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrEmpty(jwtKey))
    throw new Exception("JWT Key is missing in appsettings.json");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey))
    };
});

//
// ✅ Dependency Injection
//
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IVoteService, VoteService>();

//
// ✅ MySQL Database
//
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<VotingDbContext>(options =>
{
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString));
});

var app = builder.Build();

//
// ✅ Swagger UI
//
app.UseSwagger();
app.UseSwaggerUI();

//
// ⚠️ DO NOT use HTTPS redirect for frontend testing
//

//
// ✅ Middleware ORDER (VERY IMPORTANT)
//
app.UseCors("AllowAll");

app.UseAuthentication();   // 🔥 MUST come before Authorization
app.UseAuthorization();

app.MapControllers();

//
// ✅ DATABASE MIGRATION (Auto create tables)
//
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VotingDbContext>();

    db.Database.Migrate();

    // ❌ NO HARD-CODED ADMIN (as per your requirement)
}

app.Run();