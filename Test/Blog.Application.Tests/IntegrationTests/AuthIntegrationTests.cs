using System.Net;
using System.Text.RegularExpressions;
using BlogSite.Infrastructure.Identity;
using BlogSite.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Blog.Application.Tests.IntegrationTests;

public class AuthIntegrationTests
{
    private BlogSiteWebApplicationFactory _factory = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new BlogSiteWebApplicationFactory();
        _factory.EnsureDatabase();
    }

    [TearDown]
    public void TearDown() => _factory.Dispose();

    [Test]
    public async Task Register_AssignsReaderRole()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        var email = $"reader-{Guid.NewGuid():N}@example.com";

        var token = await GetAntiforgeryToken(client, "/Account/Register");
        var form = new Dictionary<string, string>
        {
            ["FirstName"] = "Test",
            ["LastName"] = "Reader",
            ["DateOfBirth"] = "2000-01-01",
            ["Email"] = email,
            ["Password"] = "Passw0rd!",
            ["ConfirmPassword"] = "Passw0rd!",
            ["__RequestVerificationToken"] = token
        };

        var response = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(email);
        user.ShouldNotBeNull();
        (await userManager.GetRolesAsync(user)).ShouldContain("Reader");
    }

    [Test]
    public async Task Logout_WithoutReturnUrl_RedirectsHomeAndClearsSession()
    {
        const string password = "Passw0rd!";
        var email = $"logout-{Guid.NewGuid():N}@example.com";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Logout",
                LastName = "Test"
            };
            (await userManager.CreateAsync(user, password)).Succeeded.ShouldBeTrue();
        }

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var loginToken = await GetAntiforgeryToken(client, "/Account/Login");
        var loginForm = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["__RequestVerificationToken"] = loginToken
        };
        var loginResponse = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(loginForm));
        loginResponse.StatusCode.ShouldBe(HttpStatusCode.Redirect);

        var logoutResponse = await client.GetAsync("/Account/Logout");
        logoutResponse.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        logoutResponse.Headers.Location!.ToString().ShouldBe("/");

        // The protected logout action now challenges, proving the session was cleared.
        var challenged = await client.GetAsync("/Account/Logout");
        challenged.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        challenged.Headers.Location!.ToString().ShouldContain("/Account/Login");
    }

    [Test]
    public async Task Manage_RequiresAuthentication()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync("/Account/Manage");

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().ShouldContain("/Account/Login");
    }

    [Test]
    public async Task Manage_UpdatesProfileForSignedInUser()
    {
        var email = $"profile-{Guid.NewGuid():N}@example.com";
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Original",
                LastName = "Name",
                DateOfBirth = new DateTime(1990, 1, 1)
            };
            (await userManager.CreateAsync(user, "Passw0rd!")).Succeeded.ShouldBeTrue();
        }

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var loginToken = await GetAntiforgeryToken(client, "/Account/Login");
        var loginForm = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = "Passw0rd!",
            ["__RequestVerificationToken"] = loginToken
        };
        (await client.PostAsync("/Account/Login", new FormUrlEncodedContent(loginForm)))
            .StatusCode.ShouldBe(HttpStatusCode.Redirect);

        var manageToken = await GetAntiforgeryToken(client, "/Account/Manage");
        var newEmail = $"updated-{Guid.NewGuid():N}@example.com";
        var profileForm = new Dictionary<string, string>
        {
            ["FirstName"] = "Updated",
            ["LastName"] = "Person",
            ["DateOfBirth"] = "1995-05-10",
            ["Email"] = newEmail,
            ["__RequestVerificationToken"] = manageToken
        };

        var response = await client.PostAsync("/Account/Manage", new FormUrlEncodedContent(profileForm));
        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().ShouldBe("/Account/Manage");

        using var verifyScope = _factory.Services.CreateScope();
        var verifyManager = verifyScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var updated = await verifyManager.FindByEmailAsync(newEmail);
        updated.ShouldNotBeNull();
        updated.FirstName.ShouldBe("Updated");
        updated.LastName.ShouldBe("Person");
        updated.DateOfBirth.Date.ShouldBe(new DateTime(1995, 5, 10));
        updated.UserName.ShouldBe(newEmail);
    }

    [Test]
    public async Task RootNavbar_ForSignedInUser_LinksToProfilePage()
    {
        var email = $"navbar-{Guid.NewGuid():N}@example.com";
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Navbar",
                LastName = "Test"
            };
            (await userManager.CreateAsync(user, "Passw0rd!")).Succeeded.ShouldBeTrue();
        }

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var loginToken = await GetAntiforgeryToken(client, "/Account/Login");
        var loginForm = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = "Passw0rd!",
            ["__RequestVerificationToken"] = loginToken
        };
        (await client.PostAsync("/Account/Login", new FormUrlEncodedContent(loginForm)))
            .StatusCode.ShouldBe(HttpStatusCode.Redirect);

        var html = await client.GetStringAsync("/");
        html.ShouldContain("/Account/Manage");
    }

    [Test]
    public async Task Login_AfterFiveFailures_LocksAccount()
    {
        const string password = "Passw0rd!";
        var email = $"locked-{Guid.NewGuid():N}@example.com";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Locked",
                LastName = "User"
            };
            (await userManager.CreateAsync(user, password)).Succeeded.ShouldBeTrue();
        }

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        var token = await GetAntiforgeryToken(client, "/Account/Login");
        var form = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = "WrongPass1!",
            ["__RequestVerificationToken"] = token
        };

        for (var attempt = 0; attempt < 5; attempt++)
            await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));

        using var verifyScope = _factory.Services.CreateScope();
        var verifyManager = verifyScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var lockedUser = await verifyManager.FindByEmailAsync(email);
        lockedUser.ShouldNotBeNull();
        (await verifyManager.IsLockedOutAsync(lockedUser)).ShouldBeTrue();
    }

    private static async Task<string> GetAntiforgeryToken(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        var match = Regex.Match(html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);
        if (!match.Success)
            match = Regex.Match(html,
                "value=\"([^\"]+)\"[^>]*name=\"__RequestVerificationToken\"",
                RegexOptions.IgnoreCase);

        match.Success.ShouldBeTrue("antiforgery token should be present in the form");
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }
}
