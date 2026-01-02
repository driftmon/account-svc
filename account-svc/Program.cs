using System.Text;
using AccountSvc.Authorization;
using AccountSvc.Data;
using AccountSvc.Endpoints;
using AccountSvc.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor(); // Required for AccountOwnerHandler

// Database & Services
builder.Services.AddSingleton<DbInitializer>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddSingleton<TokenService>();

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var key = Encoding.UTF8.GetBytes(builder.Configuration["Authentication:Jwt:Key"]!);
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Authentication:Jwt:Issuer"],
        ValidAudience = builder.Configuration["Authentication:Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
})
.AddOpenIdConnect(options =>
{
    // Minimal configuration for OIDC/SSO (e.g. Google)
    options.Authority = builder.Configuration["Authentication:Oidc:Authority"];
    options.ClientId = builder.Configuration["Authentication:Oidc:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Oidc:ClientSecret"];
    options.ResponseType = "code";
});
// Fido2
builder.Services.AddFido2(options =>
{
    options.ServerDomain = builder.Configuration["Fido2:ServerDomain"];
    options.ServerName = builder.Configuration["Fido2:ServerName"];
    options.Origins = new HashSet<string> { builder.Configuration["Fido2:Origin"]! };
    options.TimestampDriftTolerance = builder.Configuration.GetValue<int>("Fido2:TimestampDriftTolerance");
});

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.Admin, policy => policy.RequireRole(Policies.Roles.Admin));
    options.AddPolicy(Policies.User, policy => policy.RequireRole(Policies.Roles.User));
    options.AddPolicy(Policies.Csr, policy => policy.RequireRole(Policies.Roles.Csr));
});

var app = builder.Build();

// Initialize Database
using (var scope = app.Services.CreateScope())
{
    var p = scope.ServiceProvider.GetRequiredService<DbInitializer>();
    await p.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Register Endpoints
app.MapAuthEndpoints();
app.MapAccountEndpoints();

app.Run();

