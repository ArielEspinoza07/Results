using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using FluentValidation;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Results.FluentValidation.Tests;

public class ValidationEndpointTests
{
    // xunit v2 has no per-test cancellation token.
    private static CancellationToken Ct => CancellationToken.None;

    [Fact]
    public async Task WithValidation_ShouldReturnValidationProblemDetails_WhenRequestIsInvalid()
    {
        await using var app = await StartAsync(
            services => services.AddScoped<IValidator<CreateUser>, CreateUserValidator>(),
            app => app.MapPost("/users", (CreateUser request) => Microsoft.AspNetCore.Http.Results.Ok(request)).WithValidation());

        var response = await app.GetTestClient().PostAsJsonAsync("/users", new CreateUser(string.Empty, 20), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var problem = await ReadJsonAsync(response);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(400, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("One or more validation errors occurred.", problem.RootElement.GetProperty("title").GetString());
        Assert.Equal("Validation.General", problem.RootElement.GetProperty("code").GetString());
        Assert.False(problem.RootElement.TryGetProperty("detail", out _));
        var emailErrors = problem.RootElement.GetProperty("errors").GetProperty("Email");
        Assert.Contains(emailErrors.EnumerateArray(), e => e.GetString() == "'Email' must not be empty.");
    }

    [Fact]
    public async Task WithValidation_ShouldCallHandler_WhenRequestIsValid()
    {
        await using var app = await StartAsync(
            services => services.AddScoped<IValidator<CreateUser>, CreateUserValidator>(),
            app => app.MapPost("/users", (CreateUser request) => Microsoft.AspNetCore.Http.Results.Ok(request)).WithValidation());

        var response = await app.GetTestClient().PostAsJsonAsync("/users", new CreateUser("valid@example.com", 20), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WithValidation_ShouldCallHandler_WhenNoValidatorIsRegistered()
    {
        await using var app = await StartAsync(
            _ => { },
            app => app.MapPost("/users", (CreateUser request) => Microsoft.AspNetCore.Http.Results.Ok(request)).WithValidation());

        var response = await app.GetTestClient().PostAsJsonAsync("/users", new CreateUser(string.Empty, 0), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WithValidation_ShouldAggregateErrorsFromEveryValidatedParameter()
    {
        await using var app = await StartAsync(
            services => services
                .AddScoped<IValidator<CreateUser>, CreateUserValidator>()
                .AddScoped<IValidator<Paging>, PagingValidator>(),
            app => app.MapPost(
                    "/users",
                    (CreateUser request, [AsParameters] Paging paging) => Microsoft.AspNetCore.Http.Results.Ok())
                .WithValidation());

        var response = await app.GetTestClient().PostAsJsonAsync("/users?page=0", new CreateUser("valid@example.com", 10), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var problem = await ReadJsonAsync(response);
        var errors = problem.RootElement.GetProperty("errors");
        Assert.True(errors.TryGetProperty("Age", out _));
        Assert.True(errors.TryGetProperty("Page", out _));
    }

    [Fact]
    public async Task WithValidation_ShouldIgnorePrimitiveRouteParameters()
    {
        await using var app = await StartAsync(
            services => services.AddScoped<IValidator<CreateUser>, CreateUserValidator>(),
            app => app.MapPut(
                    "/users/{id:int}",
                    (int id, CreateUser request) => Microsoft.AspNetCore.Http.Results.Ok(id))
                .WithValidation());

        var response = await app.GetTestClient().PutAsJsonAsync("/users/7", new CreateUser("valid@example.com", 20), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WithValidation_ShouldValidateEveryEndpointOfAGroup()
    {
        await using var app = await StartAsync(
            services => services.AddScoped<IValidator<CreateUser>, CreateUserValidator>(),
            app =>
            {
                var api = app.MapGroup("/api").WithValidation();
                api.MapPost("/users", (CreateUser request) => Microsoft.AspNetCore.Http.Results.Ok(request));
            });

        var response = await app.GetTestClient().PostAsJsonAsync("/api/users", new CreateUser(string.Empty, 20), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<WebApplication> StartAsync(
        Action<IServiceCollection> configureServices,
        Action<WebApplication> mapEndpoints)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        configureServices(builder.Services);

        var app = builder.Build();
        mapEndpoints(app);

        await app.StartAsync(Ct);
        return app;
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response) =>
        await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(Ct), cancellationToken: Ct);

    public sealed record CreateUser(string Email, int Age);

    public sealed record Paging(int Page);

    private sealed class CreateUserValidator : AbstractValidator<CreateUser>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Age).GreaterThanOrEqualTo(18);
        }
    }

    private sealed class PagingValidator : AbstractValidator<Paging>
    {
        public PagingValidator()
        {
            RuleFor(x => x.Page).GreaterThan(0);
        }
    }
}