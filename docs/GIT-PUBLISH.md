# Git And GitHub Publish Guide

## Before Publish

Check these items first:

1. Update `AppAuth` values for your environment.
2. Replace `Jwt:SecretKey` with a strong secret.
3. Remove or change any example database credentials.
4. Build the project once:

```powershell
dotnet build .\src\QueryBridge\QueryBridge.csproj
```

## Suggested Repository Structure

Keep the repository like this:

```text
QueryBridge/
  .gitignore
  LICENSE
  README.md
  THIRD-PARTY-NOTICES.txt
  docs/
  src/
```

## Git Commands

If Git is installed on your machine, run:

```powershell
git init
git add .
git commit -m "Initial QueryBridge release"
```

## Connect To GitHub

Create an empty GitHub repository first, then run:

```powershell
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/QueryBridge.git
git push -u origin main
```

## If Git Is Not Installed

Install Git, then reopen the terminal and run the commands above.

Download:

- https://git-scm.com/download/win

## Recommended First Release Notes

Suggested summary:

- Single-project ASP.NET Core API
- JWT-based API authentication
- Separate database credentials per request
- MsSql, Oracle, and MySql support
- Readonly protection for query endpoint