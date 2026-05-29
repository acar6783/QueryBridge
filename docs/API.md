# QueryBridge API Guide

## Overview

QueryBridge exposes three endpoints:

- `POST /api/authentication/login`
- `POST /api/query`
- `POST /api/query/execute`

The authentication token is only for API access.
Database credentials are sent separately in each query request.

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
  "username": "admin",
  "password": "QueryBridge123!"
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
    "Username": "admin",
    "Password": "QueryBridge123!"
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

## Local Commands

Build:

```powershell
dotnet build .\src\QueryBridge\QueryBridge.csproj
```

Run:

```powershell
dotnet run --project .\src\QueryBridge\QueryBridge.csproj
```