# Configuration guide

Two modes — **do not mix** env files.

| | **Docker (full stack)** | **Local (debugging)** |
|---|-------------------------|------------------------|
| **Env file** | `.env` (from `.env.docker.example`) | `.env.local` (from `.env.local.example`) |
| **Setup** | `.\scripts\docker-up.ps1` | `.\scripts\docker-db-only.ps1` then `.\scripts\setup-local.ps1` |
| **Frontend** | http://localhost:5173 | http://localhost:5173 (`npm run dev`) |
| **API** | http://localhost:8080/api | https://localhost:7219/api |
| **Swagger** | http://localhost:8080/swagger | https://localhost:7219/swagger |
| **Frontend config** | `VITE_API_URL` in `.env` (Docker build) | `frontend/.env.development` |
| **Backend config** | `ASPNETCORE_ENVIRONMENT=Docker` + compose env | `Development` + **user-secrets** |

## Docker

```powershell
copy .env.docker.example .env
# edit .env (DB_PASSWORD, JWT_KEY)
.\scripts\docker-up.ps1
```

Stop API/UI when switching to local: `docker-compose stop api frontend`

## Local debugging

```powershell
copy .env.local.example .env.local
# Use the SAME LOCAL_DB_PASSWORD as DB_PASSWORD in .env if using Docker SQL volume
.\scripts\docker-db-only.ps1
.\scripts\setup-local.ps1

cd backend\InnomateApp.API
dotnet run --launch-profile https

# new terminal
cd frontend
npm run dev
```

Or use **Run and Debug → Full stack (API + Frontend)** in Cursor.

## Two databases (do not mix passwords)

| Database | Password file | SA password |
|----------|---------------|-------------|
| **Windows SQL** (local debugging) | `.env.local` | `Temp/mh220` (your machine) |
| **Docker SQL** (`docker-compose`) | `.env` | `Innomate@123` |

Only one can use port **1433** at a time. For local API + Windows SQL, **stop Docker DB**:

```powershell
docker-compose stop sqlserver
```

For Docker full stack, use `.env` only — do not run `setup-local.ps1` for the API inside Docker.

After editing `.env.local`:

```powershell
.\scripts\setup-local.ps1
```

## Login failed for `sa`?

- **Local API:** password must match **Windows SQL** (`LOCAL_DB_PASSWORD` in `.env.local`)
- **Docker API:** password must match **Docker SQL** (`DB_PASSWORD` in `.env`)
- Port conflict: stop the other SQL Server if both try to use 1433
