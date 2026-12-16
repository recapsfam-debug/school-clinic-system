# School Clinic deployment notes

The hosted app is the ASP.NET Core project in `Web/`. The Windows Forms app
remains separate and is not served by Render. The root `Dockerfile` and
`render.yaml` describe the web service.

## Local checks

From the `SchoolClinicSystem` directory:

```powershell
dotnet build SchoolClinicSystem.csproj
dotnet build Web/SchoolClinicWeb.csproj
dotnet publish Web/SchoolClinicWeb.csproj -c Release
```

For local web testing, set `CLINIC_ADMIN_PASSWORD` in the shell environment
before running `dotnet run --project Web/SchoolClinicWeb.csproj`. Do not put
the password in a file or command that could be committed.

## Render configuration

The Blueprint expects `CLINIC_ADMIN_PASSWORD` and `DATABASE_URL` secrets to be
entered in Render. The username defaults to `admin`; `CLINIC_ADMIN_NAME`
defaults to `Clinic Admin`. Local runs use SQLite; hosted runs use PostgreSQL.
The clinic app creates its tables in the dedicated `school_clinic` schema, so
they remain separate from other apps' default-schema tables. Patient data and
medicine stock are stored in PostgreSQL, not in the container filesystem.

The clinic service will use the existing free Postgres database in the Render
workspace rather than creating another database resource. This shares that
database's limits and expiration with the other app; it does not delete or
modify that app's service or its tables. Keep `DATABASE_URL` private and enter
the existing database's connection string directly in Render's environment
settings. Do not paste it into source, GitHub, or chat.

The Blueprint currently selects a free web plan. Render's current free-tier
documentation states that:

- Free web services spin down after 15 minutes without traffic and can take
  about a minute to start again.
- The web service filesystem is ephemeral; SQLite data there is not durable.
- The existing free Postgres database is limited to 1 GB and expires 30 days
  after creation. Render allows a 14-day grace period to upgrade after
  expiration; otherwise it deletes the database and its data.
- Free services are intended for testing, hobby projects, and previews, not
  production.

Therefore, this shared free-tier setup is suitable for a short-lived instructor
demo only. Do not store real or irreplaceable patient records on it. Recheck
Render's limits before deployment because provider terms can change.

References: [Render free instance limits](https://render.com/docs/free) and
[Render pricing](https://render.com/pricing).

## Before publishing or deploying

- Review the exact Git changes and verify local database files, secrets, and
  build outputs are excluded by `.gitignore`.
- Build and test both projects and inspect the Release publish output.
- Build the Docker image in an environment with Docker available.
- Test PostgreSQL schema creation, connectivity, and date filtering against
  PostgreSQL; local SQLite verification alone does not validate the hosted
  database path.
- After the owner authorizes publishing/deployment, enter the admin password
  privately in Render. Never commit or share it.
- After deployment, verify `/api/health`, sign-in, patient create/edit/delete,
  search and date reports, medicine creation/restocking, logout, and persistence
  across a service restart.

No GitHub repository has been initialized or connected from this workspace, and
no deployment has been performed.
