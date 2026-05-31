# QueryBridge API Guide

## Overview

QueryBridge exposes three endpoints:

- `POST /api/authentication/login`
- `POST /api/query`
- `POST /api/query/execute`

The authentication token is only for API access.
Database credentials are sent separately in each query request.

All endpoints return the same response envelope:

```json
{
  "result": null,
  "errors": [],
  "success": true
}
```

- `result` contains the endpoint-specific payload.
- `errors` contains one or more user-facing error messages.
- `success` is `true` when `errors` is empty.

## Authentication Flow

1. Authenticate with the application username and password from `AppAuth` in `appsettings.json`.
2. Receive a JWT token.
3. Use that token in the `Authorization` header.
4. Send database username and password in the request body for `query` and `execute`.

## Endpoint Details

### 1. Login

Request:

```http
POST /api/authentication/login
Content-Type: application/json

{
  "username": "querybridge-admin",
  "password": "use-a-long-random-password"
}
```

Success response:

```json
{
  "result": "eyJhbGciOi...",
  "errors": [],
  "success": true
}
```

Error responses:

- Returns `400 Bad Request` when the request body is invalid or the service configuration is incomplete.
- Returns `401 Unauthorized` when the application credentials are wrong.
- Returns `500 Internal Server Error` when token generation fails unexpectedly.

### 2. Readonly Query

Request:

```http
POST /api/query
Authorization: Bearer {token}
Content-Type: application/json

{
  "username": "sa",
  "password": "your-password",
  "sql": "SELECT TOP 10 name FROM sys.databases ORDER BY name"
}
```

Rules:

- Only readonly `SELECT` queries are accepted.
- Multi-statement SQL is rejected.
- SQL comments are rejected.
- Common write/DDL keywords are rejected.

Error responses:

- Returns `400 Bad Request` for invalid request payloads and readonly validation failures.
- Returns `502 Bad Gateway` when the database connection or command fails.
- Returns `504 Gateway Timeout` when the database request times out.
- Returns `500 Internal Server Error` for unexpected failures.

### 3. Execute

Request:

```http
POST /api/query/execute
Authorization: Bearer {token}
Content-Type: application/json

{
  "username": "sa",
  "password": "your-password",
  "sql": "UPDATE dbo.Settings SET Value = 'X' WHERE Id = 1"
}
```

Response:

- Returns affected row count in `result`.

Error responses:

- Returns `400 Bad Request` for invalid request payloads or runtime configuration issues.
- Returns `502 Bad Gateway` when the database connection or command fails.
- Returns `504 Gateway Timeout` when the database request times out.
- Returns `500 Internal Server Error` for unexpected failures.

## Configuration

Main config file:

- `src/QueryBridge/appsettings.json`

Important settings:

- `AppAuth:Username`
- `AppAuth:Password`
- `Jwt:SecretKey`
- `Jwt:TokenLifetimeMinutes`
- `Database:DatabaseType`
- `Database:MsSql`
- `Database:Oracle`
- `Database:MySql`

Default database type:

- `MsSql`

## Example appsettings.json

```json
{
  "AppAuth": {
    "Username": "querybridge-admin",
    "Password": "use-a-long-random-password"
  },
  "Jwt": {
    "SecretKey": "CHANGE_THIS_TO_A_LONG_RANDOM_SECRET_KEY",
    "TokenLifetimeMinutes": 1440
  },
  "Database": {
    "DatabaseType": "MsSql",
    "CommandTimeout": 720,
    "MsSql": {
      "Server": "127.0.0.1",
      "Port": 1433,
      "Database": "master",
      "Username": "",
      "Password": "",
      "Timeout": 30
    }
  }
}
```

Notes:

- Replace the placeholder values in `AppAuth` and `Jwt` before starting the API.
- The application refuses to start while placeholder values are still present.
- Prefer environment variables or a secret store for production deployments.

## Local Commands

Build:

```powershell
dotnet build .\src\QueryBridge\QueryBridge.csproj
```

Run:

```powershell
dotnet run --project .\src\QueryBridge\QueryBridge.csproj
```