# QueryBridge

QueryBridge is a single-project ASP.NET Core Web API for running authenticated SQL operations against multiple database engines.

It is intended for controlled internal use where API authentication and per-request database credentials are required.

Detailed guides:

- `docs/API.md`
- `docs/GIT-PUBLISH.md`

## Supported databases

- MsSql
- Oracle
- MySql

## Current API surface

- `POST /api/authentication/login`
  - Accepts the application `username` and `password` from `AppAuth` settings.
  - Returns the JWT token used by query and execute endpoints.
- `POST /api/query`
  - Accepts `{ "username": "...", "password": "...", "sql": "..." }`.
  - Only readonly `SELECT` queries are allowed.
  - Rejects multi-statement SQL, comments, and common write/DDL keywords.
- `POST /api/query/execute`
  - Accepts `{ "username": "...", "password": "...", "sql": "..." }`.
  - Executes the SQL and returns affected row count.

## Configuration

Database selection is controlled by `Database:DatabaseType` in `src/QueryBridge/appsettings.json`.

Default value:

- `MsSql`

Values:

- `MsSql`
- `Oracle`
- `MySql`

Connection details are read from:

- `Database:MsSql`
- `Database:Oracle`
- `Database:MySql`

JWT settings are read from:

- `Jwt:SecretKey`
- `Jwt:TokenLifetimeMinutes`

Example:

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
      "Username": "sa",
      "Password": "your-password",
      "Timeout": 30
    }
  }
}
```

Production notes:

- Do not commit real secrets to `appsettings.json`.
- Replace the placeholder values in `AppAuth` and `Jwt` before starting the API.
- Prefer environment variables or a deployment secret store for production values.
- The application now refuses to start if `AppAuth` or `Jwt:SecretKey` still contains placeholder values.

## Build

```powershell
dotnet build .\src\QueryBridge\QueryBridge.csproj
```

## Run

```powershell
dotnet run --project .\src\QueryBridge\QueryBridge.csproj
```

## How To Use

1. Call `POST /api/authentication/login` with application credentials.
2. Copy the returned JWT token.
3. Send the token as `Authorization: Bearer {token}` for query requests.
4. Pass database `username` and `password` in each query or execute request body.

Login example:

```http
POST /api/authentication/login
Content-Type: application/json

{
  "username": "querybridge-admin",
  "password": "use-a-long-random-password"
}
```

Readonly query example:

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

Execute example:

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

## License

- This project is licensed under the MIT License.
- Third-party license notices are listed in `THIRD-PARTY-NOTICES.txt`.

## Notes

- The repository contains a single API project under `src/QueryBridge`.
- JWT tokens authorize API access only; database credentials are sent in each query and execute request.
