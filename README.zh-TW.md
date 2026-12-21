# ghlearning-aspire-mongodb-sample

[![.NET](https://github.com/gordon-hung/ghlearning-aspire-mongodb-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-aspire-mongodb-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-aspire-mongodb-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mongodb-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-aspire-mongodb-sample)

[English](README.md) | **繁體中文**

這是一個 .NET Aspire 範例，透過 Aspire MongoDB 用戶端整合（`Aspire.MongoDB.Driver`）將使用者資料存放在 **MongoDB**。此整合會在相依性注入中註冊 `IMongoClient`，並自動設定健康檢查、記錄與遙測。Aspire app host 會啟動 MongoDB 容器，並把連線字串傳給 Web API。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- Aspire 17（`Aspire.Hosting.MongoDB`、`Aspire.MongoDB.Driver`）
- MongoDB.Driver 3
- MediatR 12.5.0（最後一個 Apache-2.0 版本；MediatR 13 之後需商業授權）
- BCrypt.Net-Next 密碼雜湊
- 透過 Aspire service defaults 的 OpenTelemetry
- xUnit 與 NSubstitute

## 專案結構

| 專案 | 職責 |
|---|---|
| `Aspire.MongoDBSample.AppHost` | Aspire app host。加入 `mongo` 伺服器、`mongodb` 資料庫，並以 `AddDotnetProject` 加入 RESTful 專案。 |
| `Aspire.MongoDBSample.ServiceDefaults` | 共用的 Aspire 預設：OpenTelemetry、健康檢查、服務探索與韌性。 |
| `Aspire.MongoDBSample.RESTful` | Web API。`UsersController` 送出 MediatR 請求；啟動時會建立種子使用者 `Gordon_Hung`。 |
| `Aspire.MongoDBSample.Core` | 應用層：MediatR handler 以及 `IUserRepository`、`IPasswordHasher`、`IUserIdGenerator` 抽象。 |
| `Aspire.MongoDBSample.Repositories` | MongoDB 實作：`UserRepository`（資料庫 `sample`、集合 `user`、`username` 唯一索引）、BCrypt `PasswordHasher` 與 36 進位 `UserIdGenerator`。 |
| `*.UnitTest` | Core、Repositories（以 NSubstitute 模擬 MongoDB 介面）與 RESTful controller 的單元測試，不需要 MongoDB 伺服器。 |

## API

| 路由 | 說明 |
|---|---|
| `GET /api/users/new-id` | 產生新的使用者 id。 |
| `POST /api/users` | 新增使用者（`userName`、`password`），回傳新 id。 |
| `GET /api/users/{id}/id` | 依 id 取得使用者。 |
| `GET /api/users/{username}/username` | 依使用者名稱取得使用者。 |
| `GET /info` | 主機資訊。 |

## 開始使用

前置需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與容器執行環境（例如 Docker Desktop，供 Aspire app host 使用）。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Aspire.MongoDBSample.AppHost
```

app host 會開啟 Aspire 儀表板，並啟動 MongoDB 與 Web API。可用 `Aspire.MongoDBSample.RESTful/Aspire.MongoDBSample.RESTful.http` 或 `/swagger` 試用 API。

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
