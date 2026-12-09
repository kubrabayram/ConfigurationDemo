# .NET Configuration Demo

Shows how configuration works in .NET: **appsettings.json, environment-specific files, environment variables** and the **Options pattern**, in a console app and an ASP.NET Core Web API, with Docker support.

## Projects
- `ConfigurationDemo` – console app reading configuration, Dockerfile included
- `WebDemo` – ASP.NET Core Web API binding settings to a typed config class

## Run
```bash
dotnet run --project WebDemo
```

## Tech
C#, .NET, ASP.NET Core, Options pattern, Docker
