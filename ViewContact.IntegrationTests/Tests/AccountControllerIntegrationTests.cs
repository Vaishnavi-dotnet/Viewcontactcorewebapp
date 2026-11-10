
using System.Net;
using ViewContact.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ViewContact.IntegrationTests.Tests;

[TestFixture]
public class AccountControllerIntegrationTests
{
    private CustomWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new CustomWebApplicationFactory();

        _factory.InitializeDatabase();

        _client = _factory.CreateClient();
    }

    [Test]
    public async Task LoginPage_ShouldReturnSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/Account/Login");

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task ContactsIndex_ShouldReturnSeededContact_ForAdmin()
    {
        // Act
        var response = await _client.GetAsync("/Contacts/Index");

        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(
            content,
            Does.Contain("Integration Test Contact"));

        Assert.That(
            content,
            Does.Contain("integration@test.com"));
    }


    [TearDown]
    public void TearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}
