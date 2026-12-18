# ShopCore API

A small shop brain built with C# and ASP.NET Core (.NET 10). It will grow, step by step, into a full shop API deployed on Azure.

## What it can do today

- `GET /health` — says the shop is alive: `{ "status": "ok" }`
- `GET /openapi/v1.json` — the menu of everything the API can do

## How to run it

```powershell
dotnet run --project ShopCore.Api --launch-profile http
```

Then open the address it shows, plus `/health`. (The `http` profile avoids the local https certificate warning while learning.)

## Tools used

- C# and .NET 10
- ASP.NET Core Web API
- Git and GitHub

## My 4-week journey

- [x] Week 1 start: tools ready, first API running, saved on GitHub
- [ ] Week 1: products, database memory, login locks, tests
- [ ] Week 2: live on Azure with CI/CD
- [ ] Week 3: Azure Functions, Service Bus, Docker
- [ ] Week 4: portfolio polish and job applications

Built as part of my journey to become a .NET + Azure software developer.