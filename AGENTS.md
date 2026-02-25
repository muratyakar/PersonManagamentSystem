# AGENTS.md

## Cursor Cloud specific instructions

### Overview

This is a .NET 8.0 microservices Personnel Management System (Personel Yönetim Sistemi) with 79 C# projects in a single Visual Studio solution (`PersonManagamentSystem.sln`). All services share a single SQL Server database (`PersonelDb`).

### Infrastructure Services (Docker)

Start these before running any application service:

```bash
sudo dockerd &>/tmp/dockerd.log &
sleep 3 && sudo chmod 666 /var/run/docker.sock

docker start sqlserver rabbitmq mongodb 2>/dev/null || {
  docker run -d --name sqlserver -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=YourStrong@Passw0rd' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
  docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
  docker run -d --name mongodb -p 27017:27017 mongo:7
}
```

### Connection Strings

Services have hardcoded connection strings pointing to `Server=MSI` (developer's machine). Override at runtime using environment variables:

```bash
ConnectionStrings__<ConnStringName>="Server=localhost,1433;Database=PersonelDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
```

Each service uses a different `<ConnStringName>` — check `Program.cs` for the `GetConnectionString("...")` call.

### Key Service Ports

| Service | Port | Connection String Name |
|---------|------|----------------------|
| PersonService | 5210 | PersonelDb |
| UsersService | 5132 | UsersDb |
| LoginService.API | 5203 | LoginsDb |
| LogsService | 5130 | LoginLogsDb |
| ApiGatewayService | 5078 | (no DB, uses ocelot.json) |
| LeaveService | 5258 | IzinDb |
| LeaveWebUI | 5252 | (no DB, calls API Gateway) |

### Running a Service

```bash
CONN_STR="Server=localhost,1433;Database=PersonelDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
cd /workspace/<ServiceDir>
ConnectionStrings__<Name>="$CONN_STR" ASPNETCORE_ENVIRONMENT=Development dotnet run --urls "http://localhost:<PORT>"
```

### EF Core Migrations

Apply migrations per service before first use:

```bash
export PATH="$PATH:/home/ubuntu/.dotnet/tools"
cd /workspace/<ServiceDir>
ConnectionStrings__<Name>="$CONN_STR" dotnet ef database update
```

### RabbitMQ

PersonService has hardcoded RabbitMQ credentials (`guest/guest`). Start RabbitMQ without custom credentials (uses default `guest/guest`).

### Build & Lint

- **Build**: `dotnet build PersonManagamentSystem.sln` (0 errors, ~115 warnings expected)
- **Lint**: `dotnet format PersonManagamentSystem.sln --verify-no-changes` (exit code 2 = formatting diffs exist in repo)
- **Restore**: `dotnet restore PersonManagamentSystem.sln`

### No Automated Tests

This repository has no test projects (no xunit/nunit/mstest references).

### Docker Compose

`docker-compose.yml` exists but references Dockerfiles that are not in the repo. Use individual `dotnet run` for local dev.
