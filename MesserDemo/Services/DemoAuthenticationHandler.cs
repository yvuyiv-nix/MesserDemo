using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace MesserDemo.Services;

public class DemoAuthenticationSchemeOptions : AuthenticationSchemeOptions
{
}

public class DemoAuthenticationHandler : AuthenticationHandler<DemoAuthenticationSchemeOptions>
{
    public DemoAuthenticationHandler(
        IOptionsMonitor<DemoAuthenticationSchemeOptions> options, 
        ILoggerFactory logger, 
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Create demo claims for demonstration purposes
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "user123"),
            new Claim(ClaimTypes.Name, "Demo Editor"),
            new Claim(ClaimTypes.Email, "demo@example.com"),
            new Claim(ClaimTypes.Role, "User"),
            new Claim("subscription", "premium"),
            new Claim("age", "25"),
            new Claim("department", "Engineering")
        };

        var identity = new ClaimsIdentity(claims, "DemoAuth");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "DemoAuth");

        return Task.FromResult(AuthenticateResult.Success(ticket));
        //return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
    }
}
