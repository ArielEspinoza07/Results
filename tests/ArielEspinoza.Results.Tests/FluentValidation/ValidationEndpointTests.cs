using System.Net.Http.Json;

using ArielEspinoza.Results.FluentValidation;

using FluentValidation;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Results.Tests.FluentValidation;

public class ValidationEndpointTests
{
    [Fact]
    public async Task WithValidation_ShouldReturnProblemDetails_WhenRequestIsInvalid()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddScoped<IValidator<TestCreateRequest>, TestCreateRequestValidator>();

        await using var app = builder.Build();
        app.MapPost("/test", (TestCreateRequest request) => Microsoft.AspNetCore.Http.Results.Ok(request))
            .WithValidation();

        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.PostAsJsonAsync("/test", new TestCreateRequest(string.Empty));

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task WithValidation_ShouldCallHandler_WhenRequestIsValid()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddScoped<IValidator<TestCreateRequest>, TestCreateRequestValidator>();

        await using var app = builder.Build();
        app.MapPost("/test", (TestCreateRequest request) => Microsoft.AspNetCore.Http.Results.Ok(request))
            .WithValidation();

        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.PostAsJsonAsync("/test", new TestCreateRequest("valid@example.com"));

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    public static IResult DummyEndpointHandler(TestCreateRequest request) =>
        Microsoft.AspNetCore.Http.Results.Ok(request);

    public sealed record TestCreateRequest(string Email);

    private sealed class TestCreateRequestValidator : AbstractValidator<TestCreateRequest>
    {
        public TestCreateRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}