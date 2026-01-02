using AccountSvc.Models;
using AccountSvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountSvc.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Authentication");

        group.MapPost("/login/mock", async ([FromBody] LoginRequest request, IAccountService accountService, TokenService tokenService) =>
        {
            // In a real app, verify password/passkey/SSO token here.
            // This is a DEMO endpoint to get a token for testing.
            var account = await accountService.GetAccountByNameAsync(request.Username);
            if (account == null)
            {
                return Results.Unauthorized();
            }

            var token = tokenService.GenerateToken(account);
            return Results.Ok(new { Token = token });
        });
    }
}

public class LoginRequest
{
    public required string Username { get; set; }
}
