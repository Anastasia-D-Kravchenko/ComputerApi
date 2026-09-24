# ComputerApi

ASP.NET Core (.NET 10) Web API with **Entity Framework Core (code-first, migrations)** and SQL Server for managing computers and their components.

## Model

`PC`, `Component`, `ComponentType`, `ComponentManufacturer` and the join entity `PCComponent` (a PC has many components).

## Endpoints

| Method | Path | Description |
|---|---|---|
| GET | `/api/pcs` | List computers |
| GET | `/api/pcs/{id}/components` | Components of one computer |
| POST | `/api/pcs` | Create a computer |
| PUT | `/api/pcs/{id}` | Update a computer |
| DELETE | `/api/pcs/{id}` | Delete a computer |

## Run

Start SQL Server in Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" \
  -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```
The connection string in `appsettings.json` uses this local placeholder password; change both together, and use an environment variable (`ConnectionStrings__DefaultConnection`) or user-secrets for anything beyond a local demo.

Then:

```bash
cd ComputerApi
dotnet ef database update
dotnet run
```

Swagger UI is available in Development.

## License

MIT, see [LICENSE](LICENSE).
