# ArielEspinoza.Results

[![CI](https://github.com/ArielEspinoza07/Results/actions/workflows/ci.yml/badge.svg)](https://github.com/ArielEspinoza07/Results/actions/workflows/ci.yml)
[![NuGet Version](https://img.shields.io/nuget/v/ArielEspinoza.Results)](https://www.nuget.org/packages/ArielEspinoza.Results)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ArielEspinoza.Results)](https://www.nuget.org/packages/ArielEspinoza.Results)
[![License](https://img.shields.io/github/license/ArielEspinoza07/Results)](https://github.com/ArielEspinoza07/Results/blob/main/LICENSE)

A lightweight and extensible **Result pattern** ecosystem for .NET 10, built with Clean Architecture and Domain-Driven Design (DDD) in mind. It includes **Smart Enum** support for error types, multiple validation errors handling, RFC 9457 `ProblemDetails` mapping, and automatic FluentValidation integration for Minimal APIs.

## Available Packages

| Package | Description | Recommended Layer |
| :--- | :--- | :--- |
| **`ArielEspinoza.Results`** | Zero-dependency core (`Result`, `Result<T>`, `Error`, `ErrorType`, `ValidationError`). | Domain / Application |
| **`ArielEspinoza.Results.AspNetCore`** | Extensions to map failed results to `IResult` (`ProblemDetails`). | Presentation / Web API |
| **`ArielEspinoza.Results.FluentValidation`** | Automatic `IEndpointFilter` (`.WithValidation()`) for Minimal APIs. | Presentation / Web API |

---

## Installation

```bash
dotnet add package ArielEspinoza.Results
dotnet add package ArielEspinoza.Results.AspNetCore
dotnet add package ArielEspinoza.Results.FluentValidation
```

---

## Quick Start

### 1. Application / Domain Layer (`ArielEspinoza.Results`)

```csharp
using ArielEspinoza.Results;

public class UserService
{
    public Result<User> GetById(Guid id)
    {
        var user = _repository.Find(id);

        if (user is null)
            return Error.NotFound("Users.NotFound", $"User with ID {id} was not found.");

        // Implicit conversion from User to Result<User>
        return user;
    }

    public Result Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Error.Validation("Users.InvalidEmail", "Email address is required.");

        return Result.Success();
    }
}
```

### 2. Multiple Validation Errors

```csharp
Error[] errors =
[
    Error.Validation("Email", "Email is required."),
    Error.Validation("Password", "Password must be at least 8 characters long.")
];

// Implicit conversion from Error[] to Result<T> wrapped in a ValidationError
return errors;
```

### 3. Minimal APIs & Automatic FluentValidation (`AspNetCore` + `FluentValidation`)

Apply `.WithValidation()` once to a `RouteGroupBuilder` (or an individual endpoint) to automatically validate any request DTO that has a registered `IValidator<T>` in Dependency Injection.

Registering validators with `AddValidatorsFromAssemblyContaining` requires FluentValidation's DI package:

```bash
dotnet add package FluentValidation.DependencyInjectionExtensions
```

```csharp
using ArielEspinoza.Results;
using ArielEspinoza.Results.AspNetCore;
using ArielEspinoza.Results.FluentValidation;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

// Automatically validates all endpoints inside /api
var api = app.MapGroup("/api")
    .WithValidation();

api.MapPost("/users", async (CreateUserRequest request, UserService service) =>
{
    Result<Guid> result = await service.CreateAsync(request);

    return result.Match(
        onSuccess: id => Results.Created($"/api/users/{id}", id),
        onFailure: failure => failure.ToProblemDetails());
});
```

### Problem details format

`ToProblemDetails()` follows [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457): `title` is the standard reason phrase of the status code, `detail` is the error message, and the error code is in the `code` extension.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "User with ID 0f8fad5b-d9cb-469f-a165-70867728950e was not found.",
  "code": "Users.NotFound"
}
```

Validation errors become a validation problem, with the messages grouped by error code (usually the field name):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["Email is required."],
    "Password": ["Password must be at least 8 characters long."]
  },
  "code": "Validation.General"
}
```

### 4. Extending `ErrorType` (Smart Enum)

Define custom error types and HTTP status codes in any consuming project without modifying the core library:

```csharp
public static class CustomErrorTypes
{
    public static readonly ErrorType TooManyRequests = new("TooManyRequests", 429);
}

var error = new Error(
    "RateLimit.Exceeded",
    "You have exceeded the request limit.",
    CustomErrorTypes.TooManyRequests);
```

---

## License

This project is licensed under the MIT License.