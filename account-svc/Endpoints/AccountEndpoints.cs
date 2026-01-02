using System.Security.Claims;
using AccountSvc.Authorization;
using AccountSvc.Models;
using AccountSvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountSvc.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/accounts").WithTags("Accounts");

        // The requested endpoint: /accounts/{accountName}
        group.MapGet("/{accountName}", async (string accountName, IAccountService accountService, ClaimsPrincipal user) =>
        {
            var account = await accountService.GetAccountByNameAsync(accountName);
            if (account == null)
            {
                return Results.NotFound();
            }

            // Authorization check
            if (!user.HasClaim(c => c.Type == ClaimTypes.Role && (c.Value == Policies.Roles.Admin || c.Value == Policies.Roles.Csr)))
            {
                // If not Admin/CSR, must be User and own the account
                if (!user.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == Policies.Roles.User) ||
                    !string.Equals(user.FindFirst("AccountName")?.Value, accountName, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.Forbid();
                }
            }

            return Results.Ok(new AccountResponse
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName,
                Email = account.Email,
                DisplayName = account.DisplayName,
                Roles = account.Roles
            });
        })
        .RequireAuthorization();

        // Create Account (Admin only mostly, or open registration)
        group.MapPost("/", async ([FromBody] Account account, IAccountService accountService) =>
        {
            // Validate, check existence, etc.
            if (await accountService.GetAccountByNameAsync(account.AccountName) != null)
            {
                return Results.Conflict("Account already exists");
            }

            // Defaults
            account.AccountId = Guid.CreateVersion7();
            account.CreatedAt = DateTime.UtcNow;

            await accountService.CreateAccountAsync(account);
            return Results.Created($"/accounts/{account.AccountName}", account);
        })
        .RequireAuthorization(Policies.Admin);
    }
}
