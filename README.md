# ghlearning-aspire-mongodb-sample

[![.NET](https://github.com/gordon-hung/ghlearning-aspire-mongodb-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-aspire-mongodb-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-aspire-mongodb-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mongodb-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mongodb-sample)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that stores users in **MongoDB** through the Aspire MongoDB client integration (`Aspire.MongoDB.Driver`). The integration registers an `IMongoClient` in dependency injection and wires up health checks, logging and telemetry. The Aspire app host starts a MongoDB container and passes its connection string to the Web API.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.MongoDB`, `Aspire.MongoDB.Driver`)
- MongoDB.Driver 3
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- OpenTelemetry through the Aspire service defaults
- xUnit and NSubstitute

## Project structure

| Project | Responsibility |
|---|---|
| `Aspire.MongoDBSample.AppHost` | Aspire app host. Adds the `mongo` server, the `mongodb` database and the RESTful project with `AddDotnetProject`. |
| `Aspire.MongoDBSample.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. |
| `Aspire.MongoDBSample.RESTful` | Web API. `UsersController` sends MediatR requests; a seed user `Gordon_Hung` is added at startup. |
| `Aspire.MongoDBSample.Core` | Application layer: MediatR handlers and the `IUserRepository`, `IPasswordHasher` and `IUserIdGenerator` abstractions. |
| `Aspire.MongoDBSample.Repositories` | MongoDB implementation: `UserRepository` (database `sample`, collection `user`, unique index on `username`), BCrypt `PasswordHasher` and base-36 `UserIdGenerator`. |
| `*.UnitTest` | Unit tests for Core, Repositories (MongoDB interfaces faked with NSubstitute) and the RESTful controllers. No MongoDB server is needed. |

## API

| Route | Description |
|---|---|
| `GET /api/users/new-id` | Generate a new user id. |
| `POST /api/users` | Add a user (`userName`, `password`); returns the new id. |
| `GET /api/users/{id}/id` | Get a user by id. |
| `GET /api/users/{username}/username` | Get a user by username. |
| `GET /info` | Host information. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop (for the Aspire app host).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Aspire.MongoDBSample.AppHost
```

The app host opens the Aspire dashboard, starts MongoDB and the Web API. Use `Aspire.MongoDBSample.RESTful/Aspire.MongoDBSample.RESTful.http` or `/swagger` to try the API.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
