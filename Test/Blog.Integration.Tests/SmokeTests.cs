using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace Blog.Integration.Tests;

public class SmokeTests
{
    private BlogSiteWebApplicationFactory _factory = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _factory = new BlogSiteWebApplicationFactory();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _factory.Dispose();

    [Test]
    public async Task ApplicationStartsAndServesHomePage()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var response = await client.GetAsync("/");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
