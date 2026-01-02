using Microsoft.AspNetCore.Authorization;

namespace AccountSvc.Authorization;

public class AccountOwnerRequirement : IAuthorizationRequirement
{
}

public class AccountOwnerHandler : AuthorizationHandler<AccountOwnerRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AccountOwnerHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AccountOwnerRequirement requirement)
    {
        var accountIdClaim = context.User.FindFirst("AccountId");
        if (accountIdClaim == null)
        {
            return Task.CompletedTask;
        }

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Task.CompletedTask;
        }

        // Check if the route contains accountId or accountName and matches the detailed claim
        // This is a simplified check. In a real scenario, you'd match the route parameter 
        // with the user's claim.
        // Assuming route is /accounts/{accountName} or {accountId}

        var routeValues = httpContext.Request.RouteValues;
        if (routeValues.TryGetValue("accountName", out var accountNameObj))
        {
            var accountName = accountNameObj?.ToString();
            // In a real app, you'd probably look up the account ID from the name 
            // or store the account name in claims too.
            var userAccountName = context.User.FindFirst("AccountName")?.Value;

            if (string.Equals(accountName, userAccountName, StringComparison.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
